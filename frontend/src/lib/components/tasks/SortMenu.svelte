<script lang="ts">
	import { page } from '$app/state';
	import ActiveCheckBox from './ActiveCheckBox.svelte';

	let sortParam = $state('');

	function sortLink(sort: string) {
		const url = new URL(page.url);
		url.searchParams.set('sort', `${sort}Asc` === sortParam ? `${sort}Desc` : `${sort}Asc`);
		return `${url.pathname}?${url.searchParams.toString()}`;
	}

	$effect(() => {
		const url = page.url;
		sortParam = url.searchParams.get('sort') || 'startdate';
	});
</script>

<!-- Sortera efter -->
<div class="dropdown sm:hidden">
	<div tabindex="0" role="button" class="btn w-52 whitespace-nowrap">Filter</div>

	<ul class="dropdown-content menu bg-base-100 rounded-box z-1 w-52 p-2 shadow-sm">
		<ActiveCheckBox />
		<p class="p-2 font-bold">Sortera efter:</p>
		<li>
			<a href={sortLink('Favourite')}> Favorit </a>
		</li>
		<li>
			<a href={sortLink('Name')}> Namn </a>
		</li>
		<li>
			<a href={sortLink('Activity')}> Aktivitet </a>
		</li>
		<li>
			<a href={sortLink('Status')}> Status </a>
		</li>
		<li>
			<a href={sortLink('StartDate')}> Startdatum </a>
		</li>
		<li>
			<a href={sortLink('Users')}> Medlemmar </a>
		</li>
	</ul>
</div>
