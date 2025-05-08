/* eslint-disable */

import { spawn, exec } from 'child_process';
import * as fs from 'fs';
import * as path from 'path';
import * as http from 'http';
import * as net from 'net'; // Import the 'net' module
import { fileURLToPath } from 'url';

// Get __dirname equivalent in ESM
const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);

// --- Configuration ---
const defaultPort = 35123; // Default port to start checking from
const backendCwd = path.resolve(__dirname, '../../../../backend'); // Path to the backend project
const frontendCwd = path.resolve(__dirname, '../../../../frontend'); // Path to the frontend project
const swaggerDestDir = path.resolve(__dirname, '../api'); // Directory to save swagger.json
const swaggerFileName = 'swagger.json'; // Name of the swagger file
const swaggerRelativePath = '/swagger/v1/swagger.json'; // Relative path for swagger endpoint
const backendStartupMessage = 'Application started'; // Message indicating backend is ready
const backendStartupTimeout = 15000; // Max time to wait for backend startup (ms)
const postStartupDelay = 2000; // Delay after backend starts before downloading swagger (ms)
// --- End Configuration ---

let backendUrl = ''; // Will be set dynamically
let swaggerSource = ''; // Will be set dynamically
const swaggerDestination = path.join(swaggerDestDir, swaggerFileName);

// Store the backend process globally so we can terminate it properly
/**
 * @type {import("child_process").ChildProcessWithoutNullStreams | null}
 */
let backendProcess = null;

/**
 * Checks if a port is available.
 * @param {number} port - The port to check.
 * @returns {Promise<boolean>} - True if the port is available, false otherwise.
 */
const isPortAvailable = (port) =>
	new Promise((resolve) => {
		const server = net.createServer();
		server.once('error', (/** @type {NodeJS.ErrnoException} */ err) => {
			// If error is EADDRINUSE, port is busy
			if (err.code === 'EADDRINUSE') {
				resolve(false);
			} else {
				// For other errors, assume something is wrong, maybe treat as unavailable
				console.error(`Error checking port ${port}:`, err.code);
				resolve(false);
			}
		});
		server.once('listening', () => {
			// Port is available, close the server
			server.close(() => resolve(true));
		});
		server.listen(port);
	});

/**
 * Finds an available port, starting from the default port.
 * @param {number} startPort - The port number to start checking from.
 * @returns {Promise<number>} - The first available port found.
 * @throws {Error} - If no port is found within a reasonable range.
 */
const findAvailablePort = async (startPort) => {
	let currentPort = startPort;
	const maxPort = startPort + 100; // Limit the search range
	while (currentPort < maxPort) {
		console.log(`Checking port ${currentPort}...`);

		if (await isPortAvailable(currentPort)) {
			console.log(`Port ${currentPort} is available.`);
			return currentPort;
		}
		console.log(`Port ${currentPort} is in use.`);
		currentPort++;
	}
	throw new Error(`Could not find an available port between ${startPort} and ${maxPort - 1}.`);
};

/**
 * Cleanup function to kill the backend process
 */
const cleanup = () => {
	if (backendProcess) {
		console.log('Terminating backend process...');
		// Force kill might be necessary on some platforms if SIGTERM doesn't work
		try {
			if (backendProcess.pid === undefined) {
				console.warn('Backend process PID is null, skipping kill.');
				return;
			}

			if (process.platform === 'win32') {
				exec(`taskkill /pid ${backendProcess.pid} /f /t`);
			} else {
				process.kill(-backendProcess.pid, 'SIGKILL'); // Kill the process group
			}
		} catch (e) {
			console.error('Failed to kill backend process:', e);
			// Fallback if group kill fails
			backendProcess.kill('SIGKILL');
		}
		backendProcess = null; // Reset the variable
	}
};

/**
 * Starts the backend server on an available port.
 * @returns {Promise<number>} - The port the backend was started on.
 * @param port {number} - The port to start the backend server on.
 */
const startBackend = (port) =>
	new Promise((resolve, reject) => {
		console.log(`Starting backend server on port ${port}...`);

		// Construct the URL argument for dotnet run
		const urlArg = `http://localhost:${port}`;

		// Spawn the backend process
		backendProcess = spawn('dotnet', ['run', `--urls=${urlArg}`], {
			cwd: backendCwd,
			shell: true,
			detached: process.platform !== 'win32' // Use detached mode for process group killing on non-Windows
		});

		let resolved = false; // Flag to prevent resolving/rejecting multiple times

		// Timeout mechanism
		const timeoutId = setTimeout(() => {
			if (!resolved) {
				resolved = true;
				console.warn(
					`Backend startup timeout (${backendStartupTimeout}ms) reached. Assuming started.`
				);
				resolve(port); // Resolve even on timeout, assuming it might still work
			}
		}, backendStartupTimeout);

		// Handle standard output
		backendProcess.stdout.on('data', (data) => {
			const output = data.toString();
			console.log(`Backend: ${output.trim()}`);
			// Check if the backend startup message is present
			if (!resolved && output.includes(backendStartupMessage)) {
				resolved = true;
				clearTimeout(timeoutId); // Clear the timeout
				console.log('Backend started successfully.');
				resolve(port);
			}
		});

		// Handle standard error
		backendProcess.stderr.on('data', (data) => {
			console.error(`Backend error: ${data.toString().trim()}`);
			// Optionally reject on specific errors if needed
		});

		// Handle process errors (e.g., command not found)
		backendProcess.on('error', (err) => {
			if (!resolved) {
				resolved = true;
				clearTimeout(timeoutId);
				console.error('Failed to start backend process:', err);
				reject(err);
			}
		});

		// Handle unexpected process exit
		backendProcess.on('close', (code) => {
			if (!resolved) {
				resolved = true;
				clearTimeout(timeoutId);
				console.error(`Backend process exited unexpectedly with code ${code}`);
				reject(new Error(`Backend process exited with code ${code}`));
			} else if (code !== 0 && code !== null) {
				// Log if it exits non-zero after we thought it started
				console.warn(`Backend process exited with code ${code} after startup.`);
			}
		});
	});

/**
 * Downloads the swagger specification.
 * @returns {Promise<void>}
 */
const downloadSwaggerSpec = () =>
	new Promise((resolve, reject) => {
		console.log(`Downloading swagger spec from ${swaggerSource}`);

		// Ensure the destination directory exists
		if (!fs.existsSync(swaggerDestDir)) {
			fs.mkdirSync(swaggerDestDir, { recursive: true });
			console.log(`Created directory: ${swaggerDestDir}`);
		}

		// Create a write stream for the destination file
		const file = fs.createWriteStream(swaggerDestination);

		// Make the HTTP GET request
		const request = http.get(swaggerSource, (response) => {
			// Check for successful status code
			if (response.statusCode !== 200) {
				file.close(); // Close the file stream
				// Attempt to delete the potentially empty/partial file
				fs.unlink(swaggerDestination, (unlinkErr) => {
					if (unlinkErr) console.error(`Error deleting partial swagger file: ${unlinkErr.message}`);
				});
				reject(
					new Error(
						`Failed to download swagger spec. Status Code: ${response.statusCode} from ${swaggerSource}`
					)
				);
				return;
			}

			// Pipe the response data to the file
			response.pipe(file);

			// Handle successful file download
			file.on('finish', () => {
				file.close(); // Ensure the file descriptor is closed
				console.log(`Downloaded swagger spec to ${swaggerDestination}`);
				resolve();
			});
		});

		// Handle network errors during the request
		request.on('error', (err) => {
			file.close(); // Close the file stream
			// Attempt to delete the potentially empty/partial file
			fs.unlink(swaggerDestination, (unlinkErr) => {
				if (unlinkErr)
					console.error(
						`Error deleting partial swagger file on request error: ${unlinkErr.message}`
					);
			});
			console.error(`Error downloading swagger spec: ${err.message}`);
			reject(err);
		});

		// Set a timeout for the download request
		request.setTimeout(10000, () => {
			// 10 seconds timeout
			request.destroy(new Error('Swagger download request timed out'));
		});
	});

/**
 * Generates the API client from swagger specification.
 * @returns {Promise<void>}
 */
const generateApiClient = () =>
	new Promise((resolve, reject) => {
		console.log('Generating API client from swagger spec...');

		// Command to generate API client types (adjust if necessary)
		const command = 'npm run generate:types';
		console.log(`Running command: "${command}" in ${frontendCwd}`);

		// Execute the command
		exec(
			command,
			{ cwd: frontendCwd }, // Execute in the frontend directory
			(error, stdout, stderr) => {
				// Log standard output and error
				if (stdout) {
					console.log(`Generation stdout:\n${stdout}`);
				}
				if (stderr) {
					// Treat stderr as warnings unless an error object exists
					if (!error) {
						console.warn(`Generation stderr:\n${stderr}`);
					} else {
						console.error(`Generation stderr:\n${stderr}`);
					}
				}

				// Check for execution errors
				if (error) {
					console.error(`Error generating API client: ${error.message}`);
					reject(error);
					return;
				}

				console.log('API client generated successfully.');
				resolve();
			}
		);
	});

/**
 * Main execution function.
 * @returns {Promise<void>}
 */
const main = async () => {
	// Set up process termination handlers
	const signals = ['SIGINT', 'SIGTERM', 'SIGQUIT'];
	signals.forEach((signal) => {
		process.on(signal, () => {
			console.log(`\nCaught ${signal}, cleaning up...`);
			cleanup();
			// Exit after cleanup. Adjust exit code if needed.
			process.exit(0);
		});
	});

	process.on('exit', (code) => {
		console.log(`Script exiting with code ${code}. Running final cleanup.`);
		cleanup(); // Ensure cleanup runs on normal exit too
	});

	process.on('uncaughtException', (err) => {
		console.error('Unhandled Exception:', err);
		cleanup();
		process.exit(1); // Exit with error code
	});

	process.on('unhandledRejection', (reason, promise) => {
		console.error('Unhandled Rejection at:', promise, 'reason:', reason);
		cleanup();
		process.exit(1); // Exit with error code
	});

	try {
		// 1. Find an available port
		const availablePort = await findAvailablePort(defaultPort);

		// 2. Set dynamic URLs based on the found port
		backendUrl = `http://localhost:${availablePort}`;
		swaggerSource = `${backendUrl}${swaggerRelativePath}`;
		console.log(`Using backend URL: ${backendUrl}`);

		// 3. Start the backend server
		await startBackend(availablePort);

		// 4. Wait a bit to ensure the backend swagger endpoint is ready
		console.log(`Waiting ${postStartupDelay}ms for backend to stabilize...`);
		await new Promise((resolve) => setTimeout(resolve, postStartupDelay));

		// 5. Download the swagger specification
		await downloadSwaggerSpec();

		// 6. Generate the API client
		await generateApiClient();

		console.log('All tasks completed successfully.');
		cleanup(); // Clean up the backend process
		process.exit(0); // Exit successfully
	} catch (error) {
		console.error('\n--- SCRIPT FAILED ---');
		if (error instanceof Error) {
			console.error(`Error: ${error.message}`);
			if (error.stack) {
				console.error(error.stack);
			}
		} else {
			console.error('An unknown error occurred:', error);
		}
		cleanup(); // Ensure cleanup happens on error
		process.exit(1); // Exit with error code
	}
};

// --- Start the script ---
main();
