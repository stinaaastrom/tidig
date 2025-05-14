<script lang="ts">
	import { TIMEZONE } from '$lib';
	import { today } from '@internationalized/date';
	import { ArrowRight, WarningCircle } from 'phosphor-svelte';
	import { superForm } from 'sveltekit-superforms';
	import { toast } from 'svelte-sonner';

	let { data } = $props();

	let disabled = $derived(data.session.role === 'User');

	let archiveDialog = $state() as HTMLDialogElement;

	const openArchiveDialog = (event: Event) => {
		event.preventDefault();
		archiveDialog.showModal();
	};

	const archive = () => {
		$form.endDate = today(TIMEZONE).toString();
		archiveDialog.close();
	};

	const unarchive = () => {
		$form.endDate = '';
	};

	const { form, errors, message, enhance } = superForm(data.form, {
		taintedMessage: 'Du har osparade ändringar. Vill du verkligen lämna sidan?',
		onResult: async ({ result }) => {
			if (result.type === 'success' || result.type === 'redirect') {
				const text = data.existingTask
					? 'Uppgiften har uppdaterats i systemet'
					: 'Uppgiften har skapats i systemet';

				toast.success(text);
			} else {
				toast.error('Något gick fel när uppgiften skulle sparas');
			}
		}
	});
</script>

<svelte:head>
	<title>{data.existingTask ? `Uppgift - ${$form.name}` : 'Skapa uppgift'}</title>
</svelte:head>

<form
	class="flex flex-col gap-4 pb-3 sm:pb-0"
	method="POST"
	action="?/{data.existingTask ? 'update' : 'create'}"
	use:enhance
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
			{disabled}
			name="name"
			minlength={1}
			required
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
		<legend class="fieldset-legend">Aktivtet (Kopieras till Excel)</legend>
		<input
			bind:value={$form.activity}
			{disabled}
			required
			name="activity"
			type="text"
			class="input w-full"
			placeholder="123 456 789"
			minlength={1}
		/>
	</fieldset>

	<!-- Start date -->
	<fieldset class="fieldset">
		<legend class="fieldset-legend">Startdatum</legend>
		<input
			bind:value={$form.startDate}
			{disabled}
			name="startDate"
			type="date"
			class="input w-full"
		/>
	</fieldset>

	<!-- End date -->
	<fieldset class="fieldset mt-4">
		<legend class="fieldset-legend">Slutdatum</legend>
		<div class="flex items-center gap-2">
			<input
				{disabled}
				name="endDate"
				bind:value={$form.endDate}
				type="date"
				class="input flex-1"
			/>
			{#if data.existingTask}
				<!-- If a endDate exists, it has been archived and thus we should unarchive next -->
				<button
					{disabled}
					onclick={$form.endDate ? unarchive : openArchiveDialog}
					type="button"
					class="btn btn-warning"
				>
					{$form.endDate ? 'Avarkivera' : 'Arkivera idag'}
				</button>
			{/if}
		</div>
	</fieldset>

	<button {disabled} class="btn btn-primary w-full">
		<!-- {data.existingTask ? 'Spara' : 'Skapa och lägg till medlemmar'} -->

		{#if data.existingTask}
			Spara
		{:else}
			Skapa och lägg till medlemmar <ArrowRight size="16" />
		{/if}
	</button>
</form>

<!-- Archive dialog -->
<dialog bind:this={archiveDialog} class="modal">
	<div class="modal-box">
		<h3 class="text-lg font-bold">Bekräfta arkivering</h3>
		<p class="py-4">Vill du verkligen arkivera uppgiften?</p>
		<div class="modal-action flex gap-2">
			<button type="button" class="btn" onclick={() => archiveDialog.close()}> Avbryt </button>
			<button type="button" class="btn btn-error" onclick={archive}> Ja, arkivera </button>
		</div>
	</div>
</dialog>
