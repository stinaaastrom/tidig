<script lang="ts">
	import type { UserView } from '$lib/api';
	import { twMerge } from 'tailwind-merge';

	const MAX_INITIALS = 2;
	const HASH_SEED = 31;
	const COLORS = [
		'bg-primary text-primary-content',
		'bg-secondary text-secondary-content',
		'bg-accent text-accent-content',
		'bg-info text-info-content',
		'bg-success text-success-content',
		'bg-warning text-warning-content',
		'bg-error text-error-content'
	] as const;

	type Props = {
		text?: string;
		user?: UserView;
		class?: string;
		color?: string;
	};

	let { user, text = '', class: className, color }: Props = $props();

	const hashStringToNumber = (str: string) => {
		let hash = 0;
		for (let i = 0; i < str.length; i++) {
			hash = (hash * HASH_SEED + str.charCodeAt(i)) >>> 0; // Ensure positive number
		}
		return hash;
	};

	const getColor = (text: string) => {
		if (color) {
			return color;
		}
		const index = hashStringToNumber(user?.name ?? text) % COLORS.length;
		return COLORS[index];
	};

	const getText = () => {
		if (user) {
			// split by space and take the first two initials
			const initials = user.name
				.split(' ')
				.map((name) => name[0])
				.join('');
			return initials;
		}

		return text;
	};
</script>

<div class="avatar avatar-placeholder font-mono">
	<div class={twMerge(['size-7 rounded-full text-sm', getColor(text), className])}>
		<span class="uppercase">{getText().slice(0, MAX_INITIALS)}</span>
	</div>
</div>
