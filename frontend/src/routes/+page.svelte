<script lang="ts">
	import {
		DownloadSimple,
		Upload,
		UploadSimple,
		Calendar,
		CalendarPlus,
		Plus,
		ArrowRight,
		ArrowLeft,
		Wrench,
		Pencil,
		PencilSlash,
		X,
		Star
	} from 'phosphor-svelte';
	import type { PageProps } from './$types';
	//import { PersistedState } from 'runed';

	let { data }: PageProps = $props();
	// const favorites = new PersistedState('favorites', []);

	type Task = (typeof data.tasks)[number];

	let favorites = $state([]) as typeof data.tasks;
	let favoriteIds = $derived(favorites.map((task) => task.id));

	function sortByFavorites(a: Task, b: Task) {
		const aIsFavorite = favoriteIds.includes(a.id);
		const bIsFavorite = favoriteIds.includes(b.id);
		if (aIsFavorite && !bIsFavorite) return -1;
		if (!aIsFavorite && bIsFavorite) return 1;
		return a.name.localeCompare(b.name);
	}

	let optionSelect = $state() as (typeof data.tasks)[number];
	let editMode = $state(false);

	let isDropdownOpen = $state(false);
	function toggleDropdown() {
		isDropdownOpen = !isDropdownOpen;
	}

	let isCalendarOpen = $state(false);
	function toggleCalendar() {
		isCalendarOpen = !isCalendarOpen;
	}

	let dateSpan = '27 Jan 2025 - 02 Feb 2025';
	let dates = $state([
		'01',
		'02',
		'03',
		'04',
		'05',
		'06',
		'07',
		'08',
		'09',
		'10',
		'11',
		'12',
		'13',
		'14',
		'15',
		'16',
		'17',
		'18',
		'19',
		'20',
		'21',
		'22',
		'23',
		'24',
		'25',
		'26',
		'27',
		'28',
		'29',
		'30',
		'31'
	]);

	let tasks: typeof data.tasks = $state([]);

	let taskIds = $derived(tasks.map((task) => task.id));
</script>

<svelte:head>
	<script type="module" src="https://unpkg.com/cally"></script>
</svelte:head>

<!-- Header -->
<h1 class="text-2xl">{dateSpan}</h1>

<!-- Controls -->
<div class="flex w-full items-center justify-between">
	<div class="flex w-full items-center gap-4">
		<div class="z-21 flex items-center gap-2">
			<div class="tooltip tooltip-bottom" data-tip="Exportera Tid">
				<button class="btn btn-square">
					<DownloadSimple size="16" />
				</button>
			</div>
		</div>
		<div class="z-21 flex items-center gap-2">
			<div class="tooltip tooltip-bottom" data-tip="Ladda upp mall">
				<button class="btn btn-square">
					<UploadSimple size="16" />
				</button>
			</div>
		</div>
		<div class="z-21 flex items-center gap-2">
			<div
				class="tooltip tooltip-bottom"
				data-tip={editMode ? 'Sluta redigera uppgifter' : 'Redigera uppgifter'}
			>
				<label class="swap btn btn-square {editMode ? 'btn-warning' : ''}">
					<input type="checkbox" bind:checked={editMode} />
					<PencilSlash class="swap-on" size="16" />
					<Pencil class="swap-off" size="16" />
				</label>
			</div>
		</div>
	</div>
	<div class="z-21 relative flex items-center gap-2">
		<div class="tooltip tooltip-bottom z-22" data-tip="Föregående månad">
			<button class="btn btn-square">
				<ArrowLeft size="16" />
			</button>
		</div>
		<div class="tooltip tooltip-bottom z-22" data-tip="Nästa månad">
			<button class="btn btn-square">
				<ArrowRight size="16" />
			</button>
		</div>
		<div class="tooltip tooltip-bottom z-22" data-tip="Välj Datum">
			<button class="btn btn-square" onclick={toggleCalendar}>
				<Calendar size="16" />
			</button>
		</div>
		{#if isCalendarOpen}
			<calendar-date
				class="cally bg-base-100 border-base-300 rounded-box z-19 absolute left-1/2 top-10 -translate-x-1/2 border shadow-lg"
			>
				<svg
					aria-label="Previous"
					class="size-4 fill-current"
					slot="previous"
					xmlns="http://www.w3.org/2000/svg"
					viewBox="0 0 24 24"><path fill="currentColor" d="M15.75 19.5 8.25 12l7.5-7.5"></path></svg
				>
				<svg
					aria-label="Next"
					class="size-4 fill-current"
					slot="next"
					xmlns="http://www.w3.org/2000/svg"
					viewBox="0 0 24 24"><path fill="currentColor" d="m8.25 4.5 7.5 7.5-7.5 7.5"></path></svg
				>
				<calendar-month></calendar-month>
			</calendar-date>
		{/if}
	</div>
</div>

<form method="POST">
	<div class="h-[75vh] overflow-x-auto">
		<table class="table-zebra table-pin-cols table-pin-rows table">
			<thead class="">
				<tr class="z-20">
					<th>
						<div class="tooltip tooltip-bottom overflow-visible pr-8" data-tip="Lägg till">
							<button class="btn btn-square btn-primary" type="button" onclick={toggleDropdown}>
								<Plus size="16" />
							</button>
						</div>
						{#if isDropdownOpen}
							<select
								class="select select-primary w-30 justify-center"
								bind:value={optionSelect}
								onchange={() => {
									tasks.unshift(optionSelect);
									isDropdownOpen = false;
								}}
							>
								<option disabled selected>Uppgift</option>
								{#each data.tasks.filter((task) => !taskIds.includes(task.id)) as task (task.id)}
									<option value={task}>{task.name}</option>
								{/each}
							</select>
						{/if}
					</th>
					{#each tasks.toSorted(sortByFavorites) as task (task.id)}
						<td class="justify-center text-center">
							{task.name}
							{#if favoriteIds.includes(task.id)}
								<div class="tooltip tooltip-bottom" data-tip="Favoriserad">
									<Star class="swap-on fill-warning" size="12" weight="fill" />
								</div>
							{/if}
							<div>
								{#if editMode}
									<div class="tooltip tooltip-bottom z-22" data-tip="Ta bort">
										<button
											class="btn btn-square btn-sm btn-error"
											type="button"
											onclick={() => {
												tasks = tasks.filter((t) => t.id !== task.id);
											}}
										>
											<X size="12" />
										</button>
									</div>

									<div
										class="tooltip tooltip-bottom"
										data-tip={favoriteIds.includes(task.id) ? 'Avfavorisera' : 'Favorisera'}
									>
										<label class="swap btn btn-square btn-sm">
											<input type="checkbox" bind:group={favorites} value={task} />
											<Star class="swap-on fill-warning " size="16" weight="fill" />
											<Star class="swap-off" size="16" />
										</label>
									</div>
								{/if}
							</div>
						</td>
					{/each}
				</tr>
			</thead>
			<tbody>
				{#each dates as date (date)}
					<tr class="h-12">
						<th class="z-10">{date}</th>
						{#each tasks as task (task.id)}
							<td class="text-center">
								<input
									name="{task.name}-{date}"
									type="text"
									class="input w-16 border-0 px-0 text-center"
									value="00:00"
								/>
							</td>
						{/each}
					</tr>
				{/each}
			</tbody>
		</table>
	</div>
	<button type="submit" class="btn btn-primary mt-4 w-full">Skicka</button>
</form>
