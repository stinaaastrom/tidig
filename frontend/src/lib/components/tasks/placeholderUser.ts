import type { User } from '$lib/db/schema';

function getInitials(user: User) {
	const names = user.name.split(' ');
	return names.map((name) => name[0]).join('') ?? 'JT';
}

function getEmail(user: User) {
	return user.name.split(' ').join('.').toLowerCase() + '@liu.se';
}
const colors = [
	'bg-neutral text-neutral-content',
	'bg-primary text-primary-content',
	'bg-secondary text-secondary-content',
	'bg-accent text-accent-content',
	'bg-info text-info-content',
	'bg-success text-success-content',
	'bg-warning text-warning-content',
	'bg-error text-error-content'
];
function hashStringToNumber(str: string) {
	let hash = 0;
	for (let i = 0; i < str.length; i++) {
		hash = (hash * 31 + str.charCodeAt(i)) >>> 0; // Ensure positive number
	}
	return hash;
}

function getColor(user: User) {
	const index = hashStringToNumber(user.id) % colors.length;
	return colors[index];
}

export { getInitials, getEmail, getColor };
