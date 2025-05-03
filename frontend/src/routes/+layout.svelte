<script lang="ts">
	import '../app.css';
	import Navbar from '$lib/components/Navbar.svelte';
	let { children, data } = $props();
</script>

<div class="flex h-dvh min-h-dvh flex-col sm:overflow-y-scroll">
	<Navbar {...data} />
	<div class="mx-auto flex w-full flex-grow flex-col gap-4 px-3 py-6 sm:max-w-[80%]">
		{@render children()}
	</div>
	<footer class="flex justify-center p-2 text-sm">TIDIG (Tidsreodvisning för DIGIT)</footer>
</div>
