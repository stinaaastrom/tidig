<script lang="ts">
	type Props = {
		liuId: string;
		iconSize: string;
		textSize: string;
	};

	let { liuId, iconSize, textSize }: Props = $props();

	const colors = [
		'bg-primary text-primary-content',
		'bg-secondary text-secondary-content',
		'bg-accent text-accent-content',
		'bg-info text-info-content',
		'bg-success text-success-content',
		'bg-warning text-warning-content',
		'bg-error text-error-content'
	];

	// Extract initials from liuId
	let initials = $state('');

	const MAX_INITIALS_LENGTH = 4;
	if (liuId?.length >= MAX_INITIALS_LENGTH) {
		initials = liuId[0].toUpperCase() + liuId[MAX_INITIALS_LENGTH - 1].toUpperCase();
	}

	const HASH_SEED = 31;
	function hashStringToNumber(str: string) {
		let hash = 0;
		for (let i = 0; i < str.length; i++) {
			hash = (hash * HASH_SEED + str.charCodeAt(i)) >>> 0; // Ensure positive number
		}
		return hash;
	}

	function getColor(liuId: string) {
		const index = hashStringToNumber(liuId) % colors.length;
		return colors[index];
	}

	// Choose a random color
	const randomColor = getColor(liuId);
</script>

<div class={`rounded-full ${iconSize} flex items-center justify-center ${textSize} ${randomColor}`}>
	{initials}
</div>
