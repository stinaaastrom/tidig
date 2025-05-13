<script lang="ts">
	type Props = {
		title: string;
		content: string;
		image?: string;
		alt?: string;
	};

	let { title, content, image, alt }: Props = $props();
</script>

<div class="flex flex-col items-center p-6 sm:p-8">
	<h2 class="mb-4 text-2xl font-bold">{title}</h2>

	{#if image}
		<img src={image} alt={alt ?? ''} class="mb-4 max-w-full rounded" />
	{/if}

	<p class="prose text-md">{content}</p>
</div>
