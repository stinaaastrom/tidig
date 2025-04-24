<script lang="ts">
	import TaskReportView from '$lib/components/tasks/TaskReportView.svelte';
	import UserCard from '$lib/components/tasks/UserCard.svelte';
	import { MagnifyingGlass, X } from 'phosphor-svelte';
	import type { TaskView, UserView } from '$lib/api';

	let { data } = $props();

	let activeTab: 'personer' | 'uppgift' = $state('uppgift');

	let selectedTasks = $state<TaskView[]>([]);
	let chosenTasks = $state<TaskView[]>([]);

	let selectedUser = $state<UserView[]>([]);
	let chosenUser = $state<UserView[]>([]);

	function confirmSelectedTasks() {
		const newTasks = selectedTasks.filter((t) => !chosenTasks.some((c) => c.id === t.id));
		chosenTasks = [...chosenTasks, ...newTasks];
		selectedTasks = [];
	}

	function confirmSelectedUsers() {
		const newUsers = selectedUser.filter((t) => !chosenUser.some((c) => c.id === t.id));
		chosenUser = [...chosenUser, ...newUsers];
		selectedUser = [];
	}

	// get all users for all selected tasks
	let users: UserView[] = $state([]);

	$effect(() => {
		for (let task of selectedTasks) {
			for (let user of task.users) {
				users.push(user);
			}
		}
	});

	// manually insert some users
	users = [
		{ id: '1', liuId: 'John Johnson' },
		{ id: '2', liuId: 'Bob Andersson' },
		{ id: '3', liuId: 'Grupp A' },
		{ id: '4', liuId: 'Grupp B' }
	];

	// let users: User[] = $state([]);

	// async function searchUsers(taskIds: string[]) {
	// 	// POST to  /api/users
	// 	const response = await fetch(`/api/users`, {
	// 		method: 'POST',
	// 		body: JSON.stringify({ taskIds }),
	// 		headers: {
	// 			'Content-Type': 'application/json'
	// 		}
	// 	});
	// 	if (response.ok) {
	// 		const data: User[] = await response.json();
	// 		users = [...users, ...data];
	// 	}
	// }
</script>

<!-- Header -->
<h1 class="text-2xl font-bold">Rapporter</h1>

<!-- Controls -->
<!-- Tabs -->
<div class="tabs tabs-lift">
	<input
		type="radio"
		name="report_tabs"
		class="tab"
		aria-label="Uppgifter"
		value="info"
		checked={true}
	/>

	<div class="tab-content border-base-300 p-4">
		{#if activeTab === 'uppgift'}
			<div class="tooltip tooltip-bottom" data-tip="Sök uppgift">
				<button class="btn btn-square">
					<MagnifyingGlass size="16" />
				</button>
			</div>
		{/if}

		<!-- Task viewer -->
		<!-- Scrollable task box -->
		<div class="flex justify-between">
			<h2 class="pt-4 text-lg font-bold">Uppgifter</h2>
		</div>
		<div class="flex flex-col items-center gap-4 pt-2">
			<div class="border-base-300 max-h-[600px] w-full overflow-y-auto rounded-lg border p-4">
				<div class="flex flex-col gap-4">
					{#if data.tasks.filter((task: TaskView) => !chosenTasks.some((c) => c.id === task.id)).length > 0}
						{#each data.tasks.filter((task: TaskView) => !chosenTasks.some((c) => c.id === task.id)) as task (task.id)}
							<!-- svelte-ignore a11y_click_events_have_key_events -->
							<!-- svelte-ignore a11y_no_static_element_interactions -->
							<div
								class="cursor-pointer"
								onclick={() => {
									if (selectedTasks.some((t) => t.id === task.id)) {
										selectedTasks = selectedTasks.filter((t) => t.id !== task.id);
									} else {
										selectedTasks = [...selectedTasks, task];
									}
								}}
							>
								<TaskReportView {task} selected={selectedTasks.some((t) => t.id === task.id)} />
							</div>
						{/each}
					{:else}
						<p class="text-sm text-gray-500">Inga uppgifter tillgängliga att välja.</p>
					{/if}
				</div>
			</div>
		</div>
		<div class="flex justify-between gap-2 pt-4">
			<button
				class="btn btn-primary"
				onclick={confirmSelectedTasks}
				disabled={selectedTasks.length === 0}
			>
				{selectedTasks.length === 1 ? 'Välj uppgift' : `Välj ${selectedTasks.length} uppgifter`}
			</button>
		</div>

		<div class="flex justify-between pt-16">
			<h2 class="text-lg font-bold">Valda uppgifter</h2>
		</div>
		<!-- Chosen tasks -->
		<div class="flex flex-col items-center gap-4 pt-2">
			<div class="border-base-300 max-h-[400px] w-full overflow-y-auto rounded-lg border p-4">
				{#if chosenTasks.length > 0}
					<div class="flex flex-col gap-4">
						{#each chosenTasks as task (task.id)}
							<div class="flex items-center justify-between gap-2">
								<TaskReportView {task} />
								<div class="tooltip tooltip-bottom z-20" data-tip="Ta bort">
									<button
										class="btn btn-square btn-sm btn-error"
										type="button"
										onclick={() => {
											chosenTasks = chosenTasks.filter((t) => t.id !== task.id);
										}}
									>
										<X size="12" />
									</button>
								</div>
							</div>
						{/each}
					</div>
				{:else}
					<p class="text-sm text-gray-500">Inga uppgifter valda ännu.</p>
				{/if}
			</div>
		</div>
	</div>

	<!-- Members Tab -->
	<input
		type="radio"
		name="report_tabs"
		class="tab"
		aria-label="Medlemmar"
		value="info2"
		disabled={chosenTasks.length === 0}
	/>

	<div class="tab-content border-base-300 p-4">
		<div class="tooltip tooltip-bottom" data-tip="Sök person">
			<button class="btn btn-square">
				<MagnifyingGlass size="16" />
			</button>
		</div>

		<!-- User viewer -->
		<!-- Scrollable user box -->
		<div class="flex justify-between">
			<h2 class="pt-4 text-lg font-bold">Personer</h2>
		</div>
		<div class="flex flex-col items-center gap-4 pt-2">
			<div class="border-base-300 max-h-[600px] w-full overflow-y-auto rounded-lg border p-4">
				<div class="flex flex-col gap-4">
					{#if users.filter((user: UserView) => !chosenUser.some((c) => c.id === user.id)).length > 0}
						{#each users.filter((user: UserView) => !chosenUser.some((c) => c.id === user.id)) as user (user.id)}
							<!-- svelte-ignore a11y_click_events_have_key_events -->
							<!-- svelte-ignore a11y_no_static_element_interactions -->
							<div
								class="cursor-pointer"
								onclick={() => {
									if (selectedUser.some((t) => t.id === user.id)) {
										selectedUser = selectedUser.filter((t) => t.id !== user.id);
									} else {
										selectedUser = [...selectedUser, user];
									}
								}}
							>
								<UserCard {user} selected={selectedUser.some((t) => t.id === user.id)} />
							</div>
						{/each}
					{:else}
						<p class="text-sm text-gray-500">Inga personer tillgängliga att välja.</p>
					{/if}
				</div>
			</div>
		</div>
		<div class="flex justify-between gap-2 pt-4">
			<button
				class="btn btn-primary"
				onclick={confirmSelectedUsers}
				disabled={selectedUser.length === 0}
			>
				{selectedUser.length === 1 ? 'Välj person' : `Välj ${selectedUser.length} personer`}
			</button>
		</div>

		<div class="flex justify-between pt-16">
			<h2 class="text-lg font-bold">Valda Personer</h2>
		</div>
		<!-- Chosen users -->
		<div class="flex flex-col items-center gap-4 pt-2">
			<div class="border-base-300 max-h-[400px] w-full overflow-y-auto rounded-lg border p-4">
				{#if chosenUser.length > 0}
					<div class="flex flex-col gap-4">
						{#each chosenUser as user (user.id)}
							<div class="flex items-center justify-between gap-2">
								<UserCard {user} />
								<div class="tooltip tooltip-bottom z-20" data-tip="Ta bort">
									<button
										class="btn btn-square btn-sm btn-error"
										type="button"
										onclick={() => {
											chosenUser = chosenUser.filter((t) => t.id !== user.id);
										}}
									>
										<X size="12" />
									</button>
								</div>
							</div>
						{/each}
					</div>
				{:else}
					<p class="text-sm text-gray-500">Inga personer valda ännu.</p>
				{/if}
			</div>
		</div>
	</div>
</div>

<!-- Buttons below -->
<div class="flex justify-between gap-2 pt-8">
	<button class="btn btn-primary" disabled={chosenUser.length === 0}>Skapa rapport</button>
</div>

