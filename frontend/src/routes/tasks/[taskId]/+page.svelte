<script lang="ts">
	import { taskInsertSchema, taskStatusEnum, taskUpdateSchema } from '$lib/db/schema';
	import { ArrowLeft, WarningCircle } from 'phosphor-svelte';
	import { dateProxy, superForm } from 'sveltekit-superforms';
	import { zod } from 'sveltekit-superforms/adapters';
	import SearchBox from './SearchBox.svelte';
	import type { User } from '$lib/types';

	let { data } = $props();

	const formSchema = data.existingTask ? taskUpdateSchema : taskInsertSchema;

	const { form, errors, message, enhance } = superForm(data.form, {
		customValidity: true,
		validators: zod(formSchema)
	});
	const proxyCreated = dateProxy(form, 'created', { format: 'date' });
	let users = $state<User[]>([]);
</script>

<a href="/tasks" class="btn btn-secondary dark:btn-outline w-32">
	<ArrowLeft size="12" />
	Backa
</a>

<form
	use:enhance
	class="card card-border bg-base-200 flex flex-col gap-4 p-4"
	method="POST"
	action="?/{data.existingTask ? 'update' : 'create'}"
>
	<h1 class="flex items-center gap-2 text-2xl font-bold">
		{#if data.existingTask}
			Redigera uppgift
		{:else}
			Skapa ny uppgift
		{/if}
	</h1>

	<!-- Display any errors from the action -->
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

	<!-- Task Status -->
	{#if data.existingTask}
		<fieldset class="fieldset">
			<legend class="fieldset-legend">Status</legend>
			<select bind:value={$form.status} class="select w-full capitalize">
				<option disabled selected>Välj status</option>
				{#each taskStatusEnum.enumValues as status (status)}
					<option value={status}>{status}</option>
				{/each}
			</select>
		</fieldset>
	{/if}

	<!-- Start date -->
	<fieldset class="fieldset">
		<legend class="fieldset-legend">Startdatum</legend>
		<input bind:value={$proxyCreated} name="created" type="date" class="input w-full" />
	</fieldset>

	<!-- Users assigned to task -->
	<div class="mt-4 flex flex-col sm:flex-row sm:justify-between">
		<h2 class="text-xl">Personer & Grupper</h2>
		<SearchBox onselect={(user) => users.push(user)} />
	</div>
	<!-- <div class="card bg-base-300 flex h-screen w-full flex-row flex-wrap justify-between gap-8 p-4"> -->
	<!-- {#each users as user (user)}
			<div class="flex w-fit items-center gap-4">
				<img class="h-8 w-8" alt="Profilbild" src="/profile.png" />
				<span class="hidden flex-col sm:flex"> {user} </span>
			</div>
		{/each} -->
	<ul class="list bg-base-100 rounded-box w-full shadow-md">
		<li class="p-4 pb-2 text-xs tracking-wide opacity-60">Most played songs this week</li>

		{#each users as user (user.id)}
			<li class="list-row">
				<div class="avatar avatar-placeholder">
					<div class="bg-neutral text-neutral-content size-10 rounded">
						<!-- <img src="https://img.daisyui.com/images/stock/photo-1534528741775-53994a69daeb.webp" /> -->
						<span class="text-xl">AI</span>
					</div>
				</div>
				<div class="list-col-grow">
					<div>{user.name}</div>
					<div class="text-xs font-semibold uppercase opacity-60">jakto054@student.liu.se</div>
				</div>
			</li>
		{/each}
	</ul>
	<!-- </div> -->

	<button type="submit" class="btn btn-primary w-full">
		{data.existingTask ? 'Spara' : 'Skapa'}
	</button>
</form>
