<script lang="ts">
	import '../app.css';
	import Navbar from '$lib/components/Navbar.svelte';
	let { children } = $props();
</script>

<div class="flex h-screen flex-col overflow-y-scroll">
	<Navbar />
	<div class="mx-auto flex w-full flex-col gap-4 px-3 py-6 sm:max-w-4xl">
		{@render children()}
	</div>
</div>
