<script lang="ts">
	import { page } from '$app/state';
	import { ArrowLeft } from 'phosphor-svelte';

	let { data, children } = $props();
	let liuId = $state('');

	$effect(() => {
		const url = page.url;
		liuId = url.searchParams.get('user') || '';
	});
</script>

<a href="/profile{liuId ? `?user=${liuId}` : ''}" class="flex items-center gap-1 hover:underline">
	<ArrowLeft size="12" />
	Profil
</a>

<h1 class="text-2xl font-bold">
	{#if data.existingTask}
		Redigera uppgift
	{:else}
		Skapa ny uppgift
	{/if}
</h1>

<div class="tabs tabs-lift">
	<a
		href="/profile/{data.taskId}"
		role="tab"
		class="tab"
		class:tab-active={page.url.pathname === `/profile/${data.taskId}`}>Information</a
	>
	<div class="tab-content bg-base-100 border-base-300 p-4 pb-0">
		{@render children()}
	</div>
	<!-- <input type="radio" aria-label="Medlemmar" class="tab" name="tabs" /> -->
	<a
		href="/tasks/{data.taskId}/users"
		class:tab-active={page.url.pathname === `/tasks/${data.taskId}/users`}
		class="tab tab-active"
		>Medlemmar
	</a>
	<div class="tab-content bg-base-100 border-base-300 p-4 pb-0">
		{@render children()}
	</div>
</div>
