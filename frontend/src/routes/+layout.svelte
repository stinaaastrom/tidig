<script lang="ts">
	import '../app.css';
	import Navbar from '$lib/components/Navbar.svelte';
	let { children, data } = $props();
</script>

<div class="flex h-screen min-h-screen flex-col overflow-y-scroll">
	<Navbar theme={data.theme} />
	<div class="mx-auto flex w-full flex-grow flex-col gap-4 px-3 py-6 sm:max-w-4xl">
		{@render children()}
	</div>
	<footer class="flex justify-center p-2 text-sm">LiU Tidsredovisningssystem</footer>
</div>
