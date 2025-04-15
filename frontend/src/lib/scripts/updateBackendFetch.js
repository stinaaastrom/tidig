import { spawn, exec } from 'child_process';
import * as fs from 'fs';
import * as path from 'path';
import * as http from 'http';
import { fileURLToPath } from 'url';

// Get __dirname equivalent in ESM
const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);

const backendUrl = 'http://localhost:35123';
const swaggerSource = `${backendUrl}/swagger/v1/swagger.json`;
const swaggerDestination = path.resolve(__dirname, '../api/swagger.json');

// Store the backend process globally so we can terminate it properly
/**
 * @type {import("child_process").ChildProcessWithoutNullStreams | null}
 */
let backendProcess = null;

/**
 * Cleanup function to kill the backend process
 */
const cleanup = () => {
	if (backendProcess) {
		console.log('Terminating backend process...');
		backendProcess.kill('SIGTERM');
	}
};

/**
 * Starts the backend server
 * @returns {Promise<void>}
 */
const startBackend = () => {
	return new Promise((resolve, reject) => {
		console.log('Starting backend server...');

		backendProcess = spawn('dotnet', ['run', '--urls=http://localhost:35123'], {
			cwd: path.resolve(__dirname, '../../../../backend'),
			shell: true
		});

		backendProcess.stdout.on('data', (data) => {
			console.log(`Backend: ${data}`);
			if (data.toString().includes('Application started')) {
				resolve();
			}
		});

		backendProcess.stderr.on('data', (data) => {
			console.error(`Backend error: ${data}`);
		});

		backendProcess.on('error', (err) => {
			console.error('Failed to start backend:', err);
			reject(err);
		});

		// Set a timeout in case the backend doesn't emit the expected startup message
		setTimeout(() => {
			resolve();
		}, 10000);
	});
};

/**
 * Downloads the swagger specification
 * @returns {Promise<void>}
 */
const downloadSwaggerSpec = () => {
	return new Promise((resolve, reject) => {
		console.log(`Downloading swagger spec from ${swaggerSource}`);

		// Ensure the destination directory exists
		const destDir = path.dirname(swaggerDestination);
		if (!fs.existsSync(destDir)) {
			fs.mkdirSync(destDir, { recursive: true });
		}

		// Download the file
		const file = fs.createWriteStream(swaggerDestination);
		http
			.get(swaggerSource, (response) => {
				if (response.statusCode !== 200) {
					reject(new Error(`Failed to download swagger spec: ${response.statusCode}`));
					return;
				}

				response.pipe(file);

				file.on('finish', () => {
					file.close();
					console.log(`Downloaded swagger spec to ${swaggerDestination}`);
					resolve();
				});
			})
			.on('error', (err) => {
				fs.unlink(swaggerDestination, () => {}); // Delete the file if there was an error
				reject(err);
			});
	});
};

/**
 * Generates the API client from swagger specification
 * @returns {Promise<void>}
 */
const generateApiClient = () => {
	return new Promise((resolve, reject) => {
		console.log('Generating API client from swagger spec...');

		const command = 'npm run types:generate';
		console.log(`Running: ${command}`);

		exec(
			command,
			{ cwd: path.resolve(__dirname, '../../../../frontend') },
			(error, stdout, stderr) => {
				if (error) {
					console.error(`Error generating API client: ${error.message}`);
					reject(error);
					return;
				}

				if (stderr) {
					console.error(`stderr: ${stderr}`);
				}

				console.log(`stdout: ${stdout}`);
				console.log('API client generated successfully');
				resolve();
			}
		);
	});
};

/**
 * Main function
 * @returns {Promise<void>}
 */
const main = async () => {
	// Set up process termination handlers
	process.on('exit', cleanup);
	process.on('SIGINT', () => {
		console.log('Caught interrupt signal');
		cleanup();
		process.exit(0);
	});
	process.on('SIGTERM', () => {
		console.log('Caught termination signal');
		cleanup();
		process.exit(0);
	});
	process.on('uncaughtException', (err) => {
		console.error('Uncaught exception:', err);
		cleanup();
		process.exit(1);
	});

	try {
		await startBackend();

		// Wait a bit to ensure the backend is fully up
		/** @type {Promise<void>} */
		await new Promise((resolve) => setTimeout(resolve, 2000));

		await downloadSwaggerSpec();
		await generateApiClient();

		console.log('All tasks completed successfully');
		cleanup();
		process.exit(0);
	} catch (error) {
		console.error('Error:', error);
		cleanup();
		process.exit(1);
	}
};

main();
