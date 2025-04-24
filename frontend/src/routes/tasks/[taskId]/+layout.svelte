<script lang="ts">
	import { page } from '$app/state';
	import { ArrowLeft } from 'phosphor-svelte';

	let { data, children } = $props();
</script>

<button
	onclick={() => history.back()}
	class="flex cursor-pointer items-center gap-1 hover:underline"
>
	<ArrowLeft size="12" />
	Tillbaka
</button>

<h1 class="text-2xl font-bold">
	{#if data.existingTask}
		Redigera uppgift
	{:else}
		Skapa ny uppgift
	{/if}
</h1>

<div class="tabs tabs-lift">
	<a
		href="/tasks/{data.taskId}"
		role="tab"
		class="tab"
		data-sveltekit-replacestate
		class:tab-active={page.url.pathname === `/tasks/${data.taskId}`}>Information</a
	>
	<div class="tab-content bg-base-100 border-base-300 p-4 pb-0">
		{@render children()}
	</div>
	<!-- <input type="radio" aria-label="Medlemmar" class="tab" name="tabs" /> -->
	<a
		href="/tasks/{data.taskId}/users"
		class:tab-active={page.url.pathname === `/tasks/${data.taskId}/users`}
		class="tab tab-active"
		data-sveltekit-replacestate
		>Medlemmar
	</a>
	<div class="tab-content bg-base-100 border-base-300 p-4 pb-0">
		{@render children()}
	</div>
</div>
