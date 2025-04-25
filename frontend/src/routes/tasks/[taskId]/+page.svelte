<script lang="ts">
	import { schemas } from '$lib/api/index.js';
	import { WarningCircle } from 'phosphor-svelte';
	import { superForm } from 'sveltekit-superforms';
	import { zod } from 'sveltekit-superforms/adapters';

	let { data } = $props();

	const formSchema = data.existingTask
		? schemas.TaskView
		: schemas.TaskCreation.omit({ liuIds: true });
	const { form, errors, message, enhance } = superForm(data.form, {
		customValidity: true,
		validators: zod(formSchema),
		dataType: 'json'
	});
	// const proxyCreated = dateProxy(form, 'created', { format: 'date' });
</script>

<form
	use:enhance
	class="flex flex-col gap-4"
	method="POST"
	action="?/{data.existingTask ? 'update' : 'create'}"
>
	<h1 class="text-2xl">Information</h1>
	<!-- Display any errors from the form submission -->
	{#if $message}
		<div role="alert" class="alert alert-error">
			<WarningCircle size="24" />
			<span>{$message}</span>
		</div>
	{/if}

	<!-- Name -->
	<fieldset class="fieldset">
		<legend class="fieldset-legend">Namn</legend>
		<input
			bind:value={$form.name}
			name="name"
			type="text"
			class="input w-full"
			placeholder="Uppgift"
			title="Kommatecken är inte tillåtet"
			pattern="[^,]*"
		/>
		{#if $errors.name}
			<p class="fieldset-label text-error">{$errors.name}</p>
		{/if}
	</fieldset>

	<!-- Activity -->
	<fieldset class="fieldset">
		<legend class="fieldset-legend">Aktivtet</legend>
		<input
			bind:value={$form.activity}
			name="activity"
			type="text"
			class="input w-full"
			placeholder="123 456 789"
		/>
		<p class="fieldset-label">Valfri</p>
	</fieldset>

	<!-- End date -->
	<!-- <fieldset class="fieldset">
		<legend class="fieldset-legend">Slutdatum</legend>
		<input bind:value={$form.endDate} name="created" type="date" class="input w-full" />
	</fieldset> -->

	<!-- Start date -->
	<fieldset class="fieldset">
		<legend class="fieldset-legend">Startdatum</legend>
		<input bind:value={$form.startDate} name="created" type="date" class="input w-full" />
	</fieldset>

	<!-- <fieldset class="fieldset">
		<legend class="fieldset-legend">Slutdatum</legend>
		<input bind:value={$form.} name="created" type="date" class="input w-full" />
	</fieldset> -->

	<button type="submit" class="btn btn-primary w-full">
		{data.existingTask ? 'Spara' : 'Skapa'}
	</button>
</form>
