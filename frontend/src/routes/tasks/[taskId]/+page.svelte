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

	let archiveDialog: HTMLDialogElement;

	const confirmArchive = (event: Event) => {
		event.preventDefault();
		archiveDialog.showModal();
	};

	const proceedArchive = () => {
		const form = document.querySelector('form');
		if (form) {
			const input = document.createElement('input');
			input.type = 'hidden';
			input.name = '_action';
			input.value = 'archive';
			form.appendChild(input);
			form.action = '?/archive';
			form.submit();
		}
	};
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

	<!-- Archive button -->
	{#if data.existingTask}
		<fieldset class="fieldset mt-4">
			<legend class="fieldset-legend">Arkiveringsdatum</legend>
			<div class="flex items-center gap-2">
				<input name="archiveDate" type="date" class="input flex-1" />
				<button
					onclick={confirmArchive}
					type="button"
					class="btn btn-error px-3 py-2 text-sm text-white"
				>
					Arkivera nu
				</button>
			</div>
		</fieldset>
	{/if}

	<!-- Archive dialog -->
	<dialog bind:this={archiveDialog} class="modal" style="scrollbar-gutter: auto">
		<div class="modal-box">
			<h3 class="text-lg font-bold">Bekräfta arkivering</h3>
			<p class="py-4">Vill du verkligen arkivera uppgiften?</p>
			<div class="modal-action flex gap-2">
				<button type="button" onclick={() => archiveDialog.close()} class="btn"> Avbryt </button>
				<button type="button" onclick={proceedArchive} class="btn btn-error text-white">
					Ja, arkivera
				</button>
			</div>
		</div>
	</dialog>

	<!-- <fieldset class="fieldset">
		<legend class="fieldset-legend">Slutdatum</legend>
		<input bind:value={$form.} name="created" type="date" class="input w-full" />
	</fieldset> -->

	<button type="submit" class="btn btn-primary mt-8 w-full">
		{data.existingTask ? 'Spara' : 'Skapa'}
	</button>
</form>
