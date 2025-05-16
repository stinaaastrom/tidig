<script lang="ts">
	import GuidePage from './GuidePage.svelte';
	import { ArrowRight, ArrowLeft, X, Book } from 'phosphor-svelte';

	type Page = {
		label: string;
		title: string;
		content: string;
		image?: string;
		alt?: string;
	};

	type Props = {
		pages: Page[];
	};

	let { pages }: Props = $props();
	let current = $state(0);
	let dialog = $state() as HTMLDialogElement;

	export function open() {
		current = 0;
		dialog.showModal();
	}

	export function close() {
		dialog.close();
	}

	const prev = () => {
		if (current > 0) current = current - 1;
	};

	const next = () => {
		if (current < pages.length - 1) current = current + 1;
	};
</script>

<div class="tooltip tooltip-bottom z-50 hidden sm:flex" data-tip="Öppna manual">
	<button class="btn btn-sm btn-primary" onclick={open}>
		<Book size="20" />
	</button>
</div>

<dialog bind:this={dialog} class="modal select-none">
	<div class="modal-box relative max-w-5xl">
		<!-- Close button (top-right) -->
		<button onclick={close} type="button" class="btn btn-sm btn-ghost absolute right-2 top-2">
			<X size="20" />
		</button>

		<!-- Page content -->
		<GuidePage {...pages[current]} />

		<!-- Left arrow (always present) -->
		<button
			onclick={prev}
			type="button"
			class="btn btn-circle btn-outline absolute left-4 top-1/2"
			disabled={current === 0}
		>
			<ArrowLeft size="20" />
		</button>

		<!-- Right arrow (always present) -->
		<button
			onclick={next}
			type="button"
			class="btn btn-circle btn-outline absolute right-4 top-1/2"
			disabled={current === pages.length - 1}
		>
			<ArrowRight size="20" />
		</button>

		<!-- Page indicator dots -->
		<div class="mt-4 flex justify-center space-x-2">
			{#each pages as page, i (i)}
				<button
					type="button"
					onclick={() => (current = i)}
					aria-label={`Gå till sida ${i + 1}: ${page.title}`}
					class="h-2 w-2 cursor-pointer rounded-full transition"
					class:bg-blue-500={i === current}
					class:bg-gray-300={i !== current}
				></button>
			{/each}
		</div>
	</div>
</dialog>
