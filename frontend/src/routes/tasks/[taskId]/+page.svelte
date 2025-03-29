<script lang="ts">
	import { taskInsertSchema, taskStatusEnum, taskUpdateSchema } from '$lib/db/schema';
	import { ArrowLeft, WarningCircle, X } from 'phosphor-svelte';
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

	function getInitials(user: User) {
		const names = user.name.split(' ');
		return names.map((name) => name[0]).join('') ?? 'JT';
	}

	function getEmail(user: User) {
		return user.name.split(' ').join('.').toLowerCase() + '@liu.se';
	}
	const colors = [
		'bg-neutral text-neutral-content',
		'bg-primary text-primary-content',
		'bg-secondary text-secondary-content',
		'bg-accent text-accent-content',
		'bg-info text-info-content',
		'bg-success text-success-content',
		'bg-warning text-warning-content',
		'bg-error text-error-content'
	];
	function hashStringToNumber(str: string) {
		let hash = 0;
		for (let i = 0; i < str.length; i++) {
			hash = (hash * 31 + str.charCodeAt(i)) >>> 0; // Ensure positive number
		}
		return hash;
	}

	function getColor(user: User) {
		const index = hashStringToNumber(user.id) % colors.length;
		return colors[index];
	}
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
		<SearchBox
			onselect={(user) => {
				// append to user if not already in list
				if (!users.some((u) => u.id === user.id)) {
					users.push(user);
				}
			}}
			ignorelist={users.map((user) => user.id)}
		/>
	</div>
	<ul class="list bg-base-100 rounded-box w-full shadow-md">
		{#each users as user, index (user.id)}
			<li class="list-row items-center">
				<div class="avatar avatar-placeholder">
					<div class="{getColor(user)} size-10 rounded-full">
						<span class="text-xl">{getInitials(user)}</span>
					</div>
				</div>
				<div class="list-col-grow">
					<div>{user.name}</div>
					<div class="text-xs font-semibold opacity-60">{getEmail(user)}</div>
				</div>
				<button
					type="button"
					class="btn btn-error btn-square btn-sm"
					onclick={() => users.splice(index, 1)}
				>
					<X size="16" />
				</button>
			</li>
		{:else}
			<li class="list-row">Ingen användare tillagd</li>
		{/each}
	</ul>

	<button type="submit" class="btn btn-primary w-full">
		{data.existingTask ? 'Spara' : 'Skapa'}
	</button>
</form>
