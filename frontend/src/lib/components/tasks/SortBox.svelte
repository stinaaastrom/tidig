<script lang="ts">
	import { goto } from '$app/navigation';
	import { page } from '$app/state';
	import { setParam } from '$lib/state.svelte';

	let sortParam = $state('');

	function sortLink(sort: string) {
		const newSort = `${sort}Asc` === sortParam ? `${sort}Desc` : `${sort}Asc`;
		goto(setParam('sort', newSort), {
			replaceState: true,
			keepFocus: true
		});
	}

	$effect(() => {
		sortParam = page.url.searchParams.get('sort') || 'startdate';
	});
</script>

<fieldset
	class="fieldset bg-base-100 border-base-300 rounded-box m-auto flex w-full flex-col justify-between border px-4 pb-4"
>
	<legend class="fieldset-legend">Sortera uppgifter</legend>
	<li>
		<button onclick={() => sortLink('Favourite')} class="justify-left flex w-full gap-2">
			Favorit
		</button>
	</li>
	<li>
		<button onclick={() => sortLink('Name')} class="justify-left flex w-full gap-2">
			Namn
		</button>
	</li>
	<li>
		<button onclick={() => sortLink('Activity')} class="justify-left flex w-full gap-2">
			Aktivitet
		</button>
	</li>
	<li>
		<button onclick={() => sortLink('Status')} class="justify-left flex w-full gap-2">
			Status
		</button>
	</li>
	<li>
		<button onclick={() => sortLink('StartDate')} class="justify-left flex w-full gap-2">
			Startdatum
		</button>
	</li>
	<li>
		<button onclick={() => sortLink('Users')} class="justify-left flex w-full gap-2">
			Medlemmar
		</button>
	</li>
</fieldset>
