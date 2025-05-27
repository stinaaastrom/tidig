import svelteConfig from './svelte.config.js';
import { includeIgnoreFile } from '@eslint/compat';
import js from '@eslint/js';
import prettier from 'eslint-config-prettier';
import svelte from 'eslint-plugin-svelte';
import globals from 'globals';
import { fileURLToPath } from 'node:url';
import ts from 'typescript-eslint';

const gitignorePath = fileURLToPath(new URL('./.gitignore', import.meta.url));

export default ts.config(
	includeIgnoreFile(gitignorePath),
	js.configs.recommended,
	...ts.configs.recommended,
	...svelte.configs.recommended,
	prettier,
	...svelte.configs['flat/prettier'],
	{
		// Add a configuration object for additional rules
		rules: {
			eqeqeq: 'error', // Use ===
			'no-console': ['error', { allow: ['warn', 'error'] }], // Warns about console statements
			'no-undef-init': 'warn', // Disallow initializing with undefined
			'no-var': 'error', // Disallow var
			'no-param-reassign': 'error', // Disallow reassigning function parameters
			'default-case': 'error', // Enforce default case in switch statements
			'no-nested-ternary': 'warn', // Disallow nested ternary expressions
			'prefer-template': 'warn', // Prefer template literals over string concatenation
			'arrow-body-style': ['warn', 'as-needed'], // Enforce consistent use of arrow functions with braces
			'no-unneeded-ternary': 'error', // Disallow unnecessary ternary expressions
			'svelte/prefer-const': 'error', // Prefer const over let
			'svelte/no-at-html-tags': 'warn',

			// TypeScript specific rules (make sure these are applied to TS files)
			// These often require the type-aware linting setup you have
			'@typescript-eslint/no-explicit-any': 'warn', // Consider making this 'error'
			'@typescript-eslint/no-empty-interface': 'error',
			'@typescript-eslint/no-unused-vars': 'error',
			'no-else-return': 'error', // Disallow else after return,
			'no-magic-numbers': ['warn', { ignore: [0, 1, -1] }]
		}
	},
	{
		languageOptions: {
			globals: {
				...globals.browser,
				...globals.node
			}
		}
	},
	{
		files: ['**/*.svelte', '**/*.svelte.ts', '**/*.svelte.js'],
		ignores: ['eslint.config.js', 'svelte.config.js'],

		languageOptions: {
			parserOptions: {
				projectService: true,
				extraFileExtensions: ['.svelte'],
				parser: ts.parser,
				svelteConfig
			}
		}
	}
);
