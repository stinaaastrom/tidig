<script lang="ts">
	import { page } from '$app/state';
	import { csvManual } from '$lib/components/guide/manuals/csvManual.js';
	import { reportManual } from '$lib/components/guide/manuals/reportManual';
	import { statisticsManual } from '$lib/components/guide/manuals/statisticsManual';
	import { taskManual } from '$lib/components/guide/manuals/taskManual';
	import GuidePage from './GuidePage.svelte';
	import type { GuideItem } from './types';
	import { ArrowLeft, ArrowRight, Book, X } from 'phosphor-svelte';

	const PAGE_MAPPINGS: Record<string, GuideItem[]> = {
		'/': csvManual,
		'/report': reportManual,
		'/statistics': statisticsManual,
		'/tasks': taskManual
	};

	let pages = $derived(PAGE_MAPPINGS[page.url.pathname] ?? []);

	let current = $state(0);
	let dialog = $state() as HTMLDialogElement;

	function open() {
		current = 0;
		dialog.showModal();
	}

	function close() {
		dialog.close();
	}

	const prev = () => {
		if (current > 0) current = current - 1;
	};

	const next = () => {
		if (current < pages.length - 1) current = current + 1;
	};
</script>

<svelte:window
	onkeydown={(e) => {
		if (e.key === 'ArrowLeft') {
			prev();
		} else if (e.key === 'ArrowRight') {
			next();
		}
	}}
/>

<!-- <div class="tooltip tooltip-bottom z-50 hidden sm:flex" data-tip="Öppna manual"> -->
<button class="btn btn-sm btn-primary fixed right-4 bottom-4 z-20 hidden sm:flex" onclick={open}>
	Manual <Book size="14" />
</button>
<!-- </div> -->

<dialog bind:this={dialog} class="modal select-none">
	<form method="dialog" class="modal-backdrop">
		<button>close</button>
	</form>

	<div class="modal-box relative max-w-5xl">
		<!-- Close button (top-right) -->
		<button
			onclick={close}
			type="button"
			class="btn btn-sm btn-ghost btn-square absolute top-2 right-2"
		>
			<X size="16" />
		</button>

		<!-- Page content -->
		<GuidePage {...pages[current]} />

		<!-- Left arrow (always present) -->
		<button
			onclick={prev}
			type="button"
			class="btn btn-circle btn-sm btn-primary absolute top-1/2 left-4"
			disabled={current === 0}
		>
			<ArrowLeft size="16" />
		</button>

		<!-- Right arrow (always present) -->
		<button
			onclick={next}
			type="button"
			class="btn btn-circle btn-sm btn-primary absolute top-1/2 right-4"
			disabled={current === pages.length - 1}
		>
			<ArrowRight size="16" />
		</button>

		<!-- Page indicator dots -->
		<div class="mt-4 flex justify-center space-x-2">
			{#each pages as page, index (index)}
				<button
					type="button"
					onclick={() => (current = index)}
					aria-label="Gå till sida {index + 1}: {page.title}"
					class={[
						'h-2 w-2 cursor-pointer rounded-full transition',
						index === current ? 'bg-info' : 'bg-base-300'
					]}
				></button>
			{/each}
		</div>
	</div>
</dialog>
