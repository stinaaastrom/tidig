<script lang="ts">
	import { page } from '$app/state';
	import Tabs from '$lib/components/layout/Tabs.svelte';
	import { ArrowLeft } from 'phosphor-svelte';
	import type { Route } from '$lib/types';

	let { data, children } = $props();

	const routes: Route[] = $derived([
		{
			href: `/tasks/${data.taskId}`,
			label: 'Information'
		},
		{
			href: `/tasks/${data.taskId}/users`,
			label: 'Medlemmar',
			// Disable the user tab before task has been created
			hidden: page.url.pathname.endsWith('/new')
		},
		{
			href: `/tasks/${data.taskId}/report`,
			label: 'Rapport',
			// Disable the report tab before task has been created
			hidden: data.session.role === 'User' || page.url.pathname.endsWith('/new')
		}
	]);
</script>

<button
	onclick={() => history.back()}
	class="flex cursor-pointer items-center gap-1 hover:underline"
>
	<ArrowLeft size="12" />
	Tillbaka
</button>

<h1 class="text-2xl font-bold">
	{#if data.task && data.session.role === 'Admin'}
		Redigera uppgift - {data.task.name}
	{:else if data.task}
		Uppgift - {data.task.name}
	{:else}
		Skapa ny uppgift
	{/if}
</h1>

<Tabs {routes}>
	{@render children()}
</Tabs>
