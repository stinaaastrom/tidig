<script lang="ts">
	type Props = {
		liuId: string;
		iconSize: string;
		textSize: string;
	};

	let { liuId, iconSize, textSize }: Props = $props();

	console.log('UserIcon received user:', liuId);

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

	// Extract initials from liuId
	let initials = $state('');

	if (liuId?.length >= 4) {
		initials = liuId[0].toUpperCase() + liuId[3].toUpperCase();
	}

	function hashStringToNumber(str: string) {
		let hash = 0;
		for (let i = 0; i < str.length; i++) {
			hash = (hash * 31 + str.charCodeAt(i)) >>> 0; // Ensure positive number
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
