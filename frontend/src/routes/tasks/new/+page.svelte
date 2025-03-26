<script lang="ts">
	import { MagnifyingGlass, WarningCircle } from 'phosphor-svelte';
	import { enhance } from '$app/forms';

	let { form } = $props();

	let name = $state('');
	let activity = $state('');
	let date = $state(new Date().toISOString().split('T')[0]);
</script>

<a href="/tasks" class="btn btn-secondary dark:btn-outline w-32"> &larr; Backa </a>

<form use:enhance class="card card-border bg-base-200 flex flex-col gap-4 p-4" method="POST">
	<h1 class="text-2xl font-bold">Skapa ny uppgift</h1>

	{#if form?.error}
		<div role="alert" class="alert alert-error">
			<WarningCircle size="24" />
			<span>{form.error}</span>
		</div>
	{/if}

	<fieldset class="fieldset">
		<legend class="fieldset-legend">Namn</legend>
		<input bind:value={name} name="name" type="text" class="input w-full" placeholder="Uppgift" />
	</fieldset>

	<fieldset class="fieldset">
		<legend class="fieldset-legend">Aktivtet</legend>
		<input
			bind:value={activity}
			name="activity"
			type="text"
			class="input w-full"
			placeholder="123 456 789"
		/>
		<p class="fieldset-label">Valfri</p>
	</fieldset>

	<fieldset class="fieldset">
		<legend class="fieldset-legend">Startdatum</legend>
		<input bind:value={date} name="date" type="date" class="input w-full" />
	</fieldset>

	<div class="mt-4 flex flex-col sm:flex-row sm:justify-between">
		<h2 class="text-xl">Personer & Grupper</h2>
		<!-- add a text input -->
		<label class="input relative w-full sm:w-auto">
			<MagnifyingGlass class="size-4 opacity-50" />
			<input type="search" class="grow" placeholder="Anders Andersson" />
		</label>
	</div>
	<div class="card bg-base-300 flex w-full flex-row flex-wrap justify-between gap-8 p-4">
		{#each { length: 4 }}
			<div class="flex w-fit items-center gap-4">
				<img class="h-8 w-8" alt="Profilbild" src="/profile.png" />
				<span class="hidden flex-col sm:flex"> jakto054 </span>
			</div>
		{/each}
	</div>

	<button type="submit" class="btn btn-primary w-full">Skapa</button>
</form>
