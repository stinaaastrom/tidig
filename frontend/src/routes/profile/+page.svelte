<script lang="ts">
	import ProfileCard from '$lib/components/profile/ProfileCard.svelte';
	import TaskList from '$lib/components/profile/TaskList.svelte';
	import type { PageProps } from './$types';

	let { data }: PageProps = $props();
	const user = data.user;
</script>

<svelte:head>
	<title>Profil</title>
</svelte:head>

<div class=" flex flex-col justify-between gap-4 sm:flex-row sm:gap-0">
	<h1 class="text-2xl font-bold">Profil</h1>
</div>

<div class="">
	<h2>Aktiva uppgifter</h2>
	{#if user}
		<ProfileCard {user} />
		<TaskList tasks={user.tasks} />
	{/if}
</div>
