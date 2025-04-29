<script lang="ts">
	const MAX_INTIALS = 4;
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
		liuId: string;
		class?: string;
		color?: string;
	};

	let { liuId, class: className, color }: Props = $props();

	let initials = $derived.by(() => {
		if (liuId?.length >= MAX_INTIALS) {
			return liuId[0].toUpperCase() + liuId[MAX_INTIALS - 1].toUpperCase();
		}
		return liuId?.toUpperCase() || '';
	});

	function hashStringToNumber(str: string) {
		let hash = 0;
		for (let i = 0; i < str.length; i++) {
			hash = (hash * HASH_SEED + str.charCodeAt(i)) >>> 0; // Ensure positive number
		}
		return hash;
	}

	function getColor(liuId: string) {
		if (color) {
			return color;
		}
		const index = hashStringToNumber(liuId) % COLORS.length;
		return COLORS[index];
	}
</script>

<div class="avatar avatar-placeholder">
	<div class="size-8 rounded-full {className} {getColor(liuId)}">
		<span>{initials}</span>
	</div>
</div>
