<script lang="ts">
	import { page } from '$app/state';
	import Tabs from '$lib/components/layout/Tabs.svelte';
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

<Tabs
	routes={[
		{
			href: `/tasks/${data.taskId}`,
			label: 'Information'
		},
		{
			href: `/tasks/${data.taskId}/users`,
			label: 'Medlemmar',
			// Disable the user tab if it has not been created yet
			disabled: page.url.pathname.endsWith('/new')
		}
	]}
	{children}
/>
