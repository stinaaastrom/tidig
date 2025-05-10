<script lang="ts">
	import TaskReportView from '$lib/components/tasks/TaskReportView.svelte';
	import UserCard from '$lib/components/tasks/UserCard.svelte';
	import { X } from 'phosphor-svelte';
	import type { TaskView, UserView } from '$lib/api';

	const USERS_VIEW = 0;
	const TASKS_VIEW = 1;
	const REPORT_VIEW = 2;

	let { data } = $props();

	let activeTab: 'personer' | 'uppgift' | 'rapport' = $state('uppgift');

	let selectedTasks = $state<TaskView[]>([]);
	let chosenTasks = $state<TaskView[]>([]);

	let selectedUser = $state<UserView[]>([]);
	let chosenUser = $state<UserView[]>([]);

	let reportValid = $state(false);
	let previousSignature = $state('');

	let searchTermTask = $state('');
	let searchTermUser = $state('');

	let viewIndex = $state(0);
	const totalViews = 4;
	const left = () => (viewIndex = (viewIndex + totalViews - 1) % totalViews);
	const right = () => (viewIndex = (viewIndex + 1) % totalViews);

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

	const toggleTask = (task: TaskView) => {
		if (selectedTasks.some((t) => t.id === task.id)) {
			selectedTasks = selectedTasks.filter((t) => t.id !== task.id);
		} else {
			selectedTasks = [...selectedTasks, task];
		}
	};

	const toggleUser = (user: UserView) => {
		if (selectedUser.some((t) => t.id === user.id)) {
			selectedUser = selectedUser.filter((t) => t.id !== user.id);
		} else {
			selectedUser = [...selectedUser, user];
		}
	};

	const generateReport = () => {
		showReport = true;
		reportValid = true;
		activeTab = 'rapport';
	};

	// get all users for all selected tasks
	let users: UserView[] = $state([]);

	$effect(() => {
		for (const task of selectedTasks) {
			for (const user of task.users) {
				users.push(user);
			}
		}
	});

	// manually insert some users
	users = [
		{ id: '1', liuId: 'John Johnson', name: 'John Johnson', employmentPercentage: 100, email: '' },
		{
			id: '2',
			liuId: 'Bob Andersson',
			name: 'Bob Andersson',
			employmentPercentage: 100,
			email: ''
		},
		{ id: '3', liuId: 'Grupp A', name: 'Grupp A', employmentPercentage: 100, email: '' },
		{ id: '4', liuId: 'Grupp B', name: 'Grupp B', employmentPercentage: 100, email: '' }
	];

	let showReport = $state(false);
	const months = [
		'Jan',
		'Feb',
		'Mar',
		'Apr',
		'May',
		'Jun',
		'Jul',
		'Aug',
		'Sep',
		'Oct',
		'Nov',
		'Dec'
	];

	$effect(() => {
		const currentSignature = JSON.stringify({
			selectedUser,
			selectedTasksLength: selectedTasks.length,
			chosenTasksLength: chosenTasks.length
		});

		if (reportValid && currentSignature !== previousSignature) {
			reportValid = false;
			showReport = false;
		}

		previousSignature = currentSignature;
	});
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
		value="uppgift"
		bind:group={activeTab}
	/>

	<div class="tab-content border-base-300 p-4">
		<div class="flex justify-between">
			{#if activeTab === 'uppgift'}
				<label class="input">
					<svg class="h-[1em] opacity-50" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24">
						<g
							stroke-linejoin="round"
							stroke-linecap="round"
							stroke-width="2.5"
							fill="none"
							stroke="currentColor"
						>
							<circle cx="11" cy="11" r="8"></circle>
							<path d="m21 21-4.3-4.3"></path>
						</g>
					</svg>
					<input type="search" bind:value={searchTermTask} required placeholder="Search" />
				</label>
			{/if}
		</div>

		<!-- Task viewer -->

		<!-- Scrollable task box -->
		<div class="flex justify-between">
			<h2 class="pt-4 text-lg font-bold">Uppgifter</h2>
		</div>
		<div class="flex flex-col items-center gap-4 pt-2">
			<div class="border-base-300 max-h-[600px] w-full overflow-y-auto rounded-lg border p-4">
				<div class="flex flex-col gap-4">
					{#if data.tasks.filter((task: TaskView) => !chosenTasks.some((c) => c.id === task.id) && task.name
								.toLowerCase()
								.includes(searchTermTask.toLowerCase())).length > 0}
						{#each data.tasks.filter((task: TaskView) => !chosenTasks.some((c) => c.id === task.id) && task.name
									.toLowerCase()
									.includes(searchTermTask.toLowerCase())) as task (task.id)}
							<div
								role="button"
								tabindex="0"
								class="cursor-pointer"
								onclick={() => toggleTask(task)}
								onkeydown={(e) => {
									if (e.key === 'Enter' || e.key === ' ') toggleTask(task);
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
			<div class="tooltip tooltip-bottom" data-tip="Välj antalet valda uppgifter.">
				<button
					class="btn btn-primary"
					onclick={confirmSelectedTasks}
					disabled={selectedTasks.length === 0}
				>
					{selectedTasks.length === 1 ? 'Välj uppgift' : `Välj ${selectedTasks.length} uppgifter`}
				</button>
			</div>
			<button
				onclick={() => {
					chosenTasks = data.tasks;
				}}
				class="btn btn-primary tooltip tooltip-bottom"
				data-tip="Välj alla uppgifter.">Alla</button
			>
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
		value="personer"
		bind:group={activeTab}
		disabled={chosenTasks.length === 0}
	/>

	<div class="tab-content border-base-300 p-4">
		<div class="flex justify-between">
			{#if activeTab === 'personer'}
				<label class="input">
					<svg class="h-[1em] opacity-50" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24">
						<g
							stroke-linejoin="round"
							stroke-linecap="round"
							stroke-width="2.5"
							fill="none"
							stroke="currentColor"
						>
							<circle cx="11" cy="11" r="8"></circle>
							<path d="m21 21-4.3-4.3"></path>
						</g>
					</svg>
					<input type="search" bind:value={searchTermUser} required placeholder="Search" />
				</label>
			{/if}
		</div>

		<!-- User viewer -->
		<!-- Scrollable user box -->
		<div class="flex justify-between">
			<h2 class="pt-4 text-lg font-bold">Personer</h2>
		</div>
		<div class="flex flex-col items-center gap-4 pt-2">
			<div class="border-base-300 max-h-[600px] w-full overflow-y-auto rounded-lg border p-4">
				<div class="flex flex-col gap-4">
					{#if users.filter((user: UserView) => !chosenUser.some((c) => c.id === user.id) && user.liuId
								.toLowerCase()
								.includes(searchTermUser.toLowerCase())).length > 0}
						{#each users.filter((user: UserView) => !chosenUser.some((c) => c.id === user.id) && user.liuId
									.toLowerCase()
									.includes(searchTermUser.toLowerCase())) as user (user.id)}
							<div
								role="button"
								tabindex="0"
								class="cursor-pointer"
								onclick={() => toggleUser(user)}
								onkeydown={(e) => {
									if (e.key === 'Enter' || e.key === ' ') toggleUser(user);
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
			<button
				onclick={() => {
					chosenUser = users;
				}}
				class="btn btn-primary tooltip tooltip-bottom"
				data-tip="Välj alla uppgifter.">Alla</button
			>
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

	<!-- Report Tab -->
	<input
		type="radio"
		name="report_tabs"
		class="tab"
		aria-label="Rapport"
		value="rapport"
		bind:group={activeTab}
		disabled={!reportValid}
	/>

	<div class="tab-content border-base-300 p-4">
		{#if activeTab === 'rapport' && showReport}
			<h2 class="mb-4 text-xl font-bold">Rapport</h2>

			<!-- navigation -->
			<div class="mb-4 flex justify-end gap-2">
				<button class="btn btn-sm" onclick={left}>←</button>
				<button class="btn btn-sm" onclick={right}>→</button>
			</div>

			<!-- view 0: per-user / per-month (JUST NU FUNKAR ALLA LIKADANT MÅSTE FÅ ROUTES TILL DETTA FRÅN DATABASEN) -->
			{#if viewIndex === USERS_VIEW}
				<div class="overflow-x-auto">
					<table class="table-xs table-zebra table w-full">
						<thead>
							<tr>
								<th>#</th>
								<th>Användare</th>
								{#each months as m, index (index)}<th>{m}</th>{/each}
							</tr>
						</thead>
						<tbody>
							{#each data.tableRows as row, i (i)}
								<tr>
									<th>{i + 1}</th>
									<td>{row.name}</td>
									{#each row.values as value, index (index)}
										<td>{value.minutes ?? 0}</td>
									{/each}
								</tr>
							{/each}
						</tbody>
					</table>
				</div>

				<!-- view 1: per-person contributions to projects (JUST NU FUNKAR ALLA LIKADANT MÅSTE FÅ ROUTES TILL DETTA FRÅN DATABASEN) -->
			{:else if viewIndex === TASKS_VIEW}
				<div class="overflow-x-auto">
					<table class="table-xs table-zebra table w-full">
						<thead>
							<tr>
								<th>Uppgift</th>
								{#each months as m, index (index)}<th>{m}</th>{/each}
							</tr>
						</thead>
						<tbody>
							{#each data.tableRows as row, index (index)}
								<tr>
									<td>{row.name}</td>
									{#each row.values as value, index (index)}
										<td>{value.minutes ?? 0}</td>
									{/each}
								</tr>
							{/each}
						</tbody>
					</table>
				</div>

				<!-- view 2: total time per project (JUST NU FUNKAR ALLA LIKADANT MÅSTE FÅ ROUTES TILL DETTA FRÅN DATABASEN) -->
			{:else if viewIndex === REPORT_VIEW}
				<div class="overflow-x-auto">
					<table class="table-xs table-zebra table w-full">
						<thead>
							<tr>
								<th>Uppgift</th>
								{#each months as m, index (index)}<th>{m}</th>{/each}
							</tr>
						</thead>
						<tbody>
							{#each data.tableRows as row, index (index)}
								<tr>
									<td>{row.name}</td>
									{#each row.values as value, index (index)}
										<td>{value.minutes ?? 0}</td>
									{/each}
								</tr>
							{/each}
						</tbody>
					</table>
				</div>

				<!-- view 3: per-project contributors (JUST NU FUNKAR ALLA LIKADANT MÅSTE FÅ ROUTES TILL DETTA FRÅN DATABASEN) -->
			{:else}
				<div class="overflow-x-auto">
					<table class="table-xs table-zebra table w-full">
						<thead>
							<tr>
								<th>Person</th>
								{#each months as m, index (index)}<th>{m}</th>{/each}
							</tr>
						</thead>
						<tbody>
							{#each data.tableRows as row, index (index)}
								<tr>
									<td>{row.name}</td>
									{#each row.values as value, index (index)}
										<td>{value.minutes ?? 0}</td>
									{/each}
								</tr>
							{/each}
						</tbody>
					</table>
				</div>
			{/if}
		{:else}
			<p class="text-sm text-gray-500">Ingen rapport tillgänglig.</p>
		{/if}
	</div>
</div>

<!-- Buttons below -->
<button
	class="btn btn-primary mt-8"
	disabled={chosenUser.length === 0}
	onclick={() => {
		generateReport();
	}}
>
	Skapa rapport
</button>
