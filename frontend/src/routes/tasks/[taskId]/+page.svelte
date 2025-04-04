<script lang="ts">
	import {
		taskInsertSchema,
		taskStatusEnum,
		taskUpdateSchema,
		taskStatusSwedish
	} from '$lib/db/schema';
	import { ArrowLeft, WarningCircle, X } from 'phosphor-svelte';
	import { dateProxy, superForm } from 'sveltekit-superforms';
	import { zod } from 'sveltekit-superforms/adapters';
	import { page } from '$app/state';
	import { goto } from '$app/navigation';
	import { getEmail, getColor, getInitials } from '$lib/components/tasks/placeholderUser';

	import SearchBox from './SearchBox.svelte';

	import type { User } from '$lib/types';

	let { data } = $props();
	const uid = $props.id();

	const formSchema = data.existingTask ? taskUpdateSchema : taskInsertSchema;
	const { form, errors, message, enhance } = superForm(data.form, {
		customValidity: true,
		validators: zod(formSchema)
	});
	const proxyCreated = dateProxy(form, 'created', { format: 'date' });

	let users: User[] = $state(data.members);
	let tab = $derived(page.url.searchParams.get('tab') ?? 'info') as 'info' | 'members';

	async function addUser(user: User) {
		// POST to  /api/task/{taskId}/addUser
		const response = await fetch(`/api/task/${$form.id}/addUser`, {
			method: 'POST',
			body: JSON.stringify({ userId: user.id }),
			headers: {
				'Content-Type': 'application/json'
			}
		});
		if (response.ok && !users.some((u) => u.id === user.id)) {
			users.unshift(user);
		}
	}

	async function removeUser(user: User) {
		// POST to  /api/task/{taskId}/removeUser
		const response = await fetch(`/api/task/${$form.id}/removeUser`, {
			method: 'POST',
			body: JSON.stringify({ userId: user.id }),
			headers: {
				'Content-Type': 'application/json'
			}
		});
		if (response.ok) {
			users = users.filter((u) => u.id !== user.id);
		}
	}

	$effect(() => {
		// replace tab query param with current tab when switching tabs
		const url = new URL(window.location.href);
		url.searchParams.set('tab', tab);
		goto(url.pathname + url.search, { replaceState: true });
	});
</script>

<a href="/tasks" class="flex items-center gap-1 hover:underline">
	<ArrowLeft size="12" />
	Uppgifter
</a>

<h1 class="text-2xl font-bold">
	{#if data.existingTask}
		Redigera uppgift
	{:else}
		Skapa ny uppgift
	{/if}
</h1>

<div class="tabs tabs-lift">
	<input
		type="radio"
		name="{uid}_tabs"
		class="tab"
		aria-label="Information"
		bind:group={tab}
		value="info"
	/>
	<div class="tab-content bg-base-100 border-base-300 p-4 pb-0">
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

			<!-- Task Status -->
			{#if data.existingTask}
				<fieldset class="fieldset">
					<legend class="fieldset-legend">Status</legend>
					<select name="status" bind:value={$form.status} class="select w-full capitalize">
						<option disabled selected>Välj status</option>
						{#each taskStatusEnum.enumValues as status (status)}
							<option value={status}>{taskStatusSwedish(status)}</option>
						{/each}
					</select>
				</fieldset>
			{/if}

			<!-- Start date -->
			<fieldset class="fieldset">
				<legend class="fieldset-legend">Startdatum</legend>
				<input bind:value={$proxyCreated} name="created" type="date" class="input w-full" />
			</fieldset>
			<button type="submit" class="btn btn-primary w-full">
				{data.existingTask ? 'Spara' : 'Skapa'}
			</button>
		</form>
	</div>

	<input
		type="radio"
		disabled={!data.existingTask}
		name="{uid}_tabs"
		class="tab"
		aria-label="Medlemmar"
		bind:group={tab}
		value="members"
	/>
	<div class="tab-content bg-base-100 border-base-300 p-4 pb-0">
		<!-- Users assigned to task -->
		<div class="flex flex-col sm:flex-col sm:justify-between">
			<h2 class="mb-2 text-2xl">Personer och Grupper</h2>
			<SearchBox onselect={(user) => addUser(user)} />
		</div>
		<ul class="list bg-base-100 rounded-box mt-6 w-full">
			{#each users as user (user.id)}
				<li class="list-row items-center">
					<div class="avatar avatar-placeholder">
						<div class="{getColor(user)} size-10 rounded-full">
							<span class="text-lg">{getInitials(user)}</span>
						</div>
					</div>
					<div class="list-col-grow">
						<div>{user.name}</div>
						<div class="text-xs font-semibold opacity-60">{getEmail(user)}</div>
					</div>
					<button
						type="button"
						class="btn btn-error btn-square btn-sm"
						onclick={() => removeUser(user)}
					>
						<X size="16" />
					</button>
				</li>
			{:else}
				<!-- If the list contains 0 elements -->
				<li class="list-row">Inga tillagda användare</li>
			{/each}
		</ul>
	</div>
</div>
