<script lang="ts">
	import '../app.css';
	import Navbar from '$lib/components/Navbar.svelte';
	import { Toaster } from 'svelte-sonner';

	let { children, data } = $props();
</script>

<Toaster closeButton />

<div class="flex h-dvh min-h-dvh flex-col sm:overflow-y-scroll">
	<Navbar {...data} />
	<div class="mx-auto flex w-full flex-grow flex-col gap-4 px-3 py-6 xl:max-w-[80%]">
		{@render children()}
	</div>
	<footer class="flex flex-col items-center justify-center p-2 text-sm">
		<!-- <img src="/favicon.svg" class="w-8 h-8" alt="TIDIG logo">
		<p class="text-lg">TIDIG</p> -->
		<!-- <img src="/favicon.svg" class="w-6 h-6" alt="TIDIG logo">
		<p class="text-md">TIDIG</p> -->
		<!-- <img src="/favicon.svg" class="w-4 h-4" alt="TIDIG logo">
		<p class="text-xs">TIDIG</p> -->
	</footer>
	<footer class="flex items-center justify-center p-2 text-sm gap-1">
		<!-- <img src="/favicon.svg" class="w-8 h-8" alt="TIDIG logo">
		<p class="text-2xl">TIDIG</p> -->
		<img src="/favicon.svg" class="w-6 h-6" alt="TIDIG Footer Logo">
		<p class="text-xl">TIDIG</p>
		<!-- <img src="/favicon.svg" class="w-4 h-4" alt="TIDIG logo">
		<p class="text-lg">TIDIG</p> -->
	</footer>
</div>
