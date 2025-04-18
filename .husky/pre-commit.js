#!/usr/bin/env node

const { execSync } = require("child_process");
const path = require("path");

// Helper function to run commands and log output
function runCommand(command, directory, description) {
  const cwd = path.join(process.cwd(), directory);
  console.log(`🔍 Running ${description}...`);

  try {
    execSync(command, {
      cwd: cwd,
      stdio: "inherit",
    });
    console.log(`✅ ${description} passed`);
    return true;
  } catch (error) {
    console.log(`❌ ${description} failed`);
    return false;
  }
}

// Run all checks
let success = true;

// Frontend checks
console.log("\n=== FRONTEND CHECKS ===");
// success =
//   runCommand("npm run types:full", "frontend", "Frontend type check") &&
//   success;
success =
  runCommand("npm run format", "frontend", "Frontend format") && success;
success = runCommand("npm run check", "frontend", "Frontend check") && success;

// Backend checks
console.log("\n=== BACKEND CHECKS ===");
success =
  runCommand("dotnet csharpier src", "backend", "Backend formatting") &&
  success;

// Exit with appropriate code
process.exit(success ? 0 : 1);
