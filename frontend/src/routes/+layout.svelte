<script lang="ts">
	import Navbar from '$lib/components/Navbar.svelte';
	import '../app.css';
	import { Toaster } from 'svelte-sonner';

	let { children, data } = $props();
</script>

<Toaster closeButton />

<div class="flex h-dvh min-h-dvh flex-col sm:overflow-y-scroll">
	<Navbar {...data} />
	<div class="mx-auto flex w-full flex-grow flex-col gap-4 px-3 py-6 xl:max-w-[80%]">
		{@render children()}
	</div>
	<footer
		class="flex justify-center p-2 text-sm items-center gap-1"
		title="Tidsredovisningssystem för DIGIT"
	>
		<img src="/favicon.svg" class="w-6 h-6" alt="TIDIG logo" />
		TIDIG
	</footer>
</div>
