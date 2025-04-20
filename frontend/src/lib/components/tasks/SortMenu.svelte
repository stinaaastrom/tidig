<script lang="ts">
	import { page } from '$app/state';

	let sortParam = $state('');

	function sortLink(sort: string) {
		const url = new URL(page.url);
		sort = `${sort}Asc` === sortParam ? `${sort}Desc` : `${sort}Asc`;
		url.searchParams.set('sort', sort);
		return `${url.pathname}?${url.searchParams.toString()}`;
	}

	$effect(() => {
		const url = page.url;
		sortParam = url.searchParams.get('sort') || 'startdate';
	});
</script>

<!-- Sortera efter -->
<div class="dropdown sm:hidden">
	<div tabindex="0" role="button" class="btn w-auto whitespace-nowrap">Sortera efter</div>
	<ul class="dropdown-content menu bg-base-100 rounded-box z-1 w-52 p-2 shadow-sm">
		<li>
			<a href={sortLink('Favorite')}> Favorit </a>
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
			<a href={sortLink('Members')}> Medlemmar </a>
		</li>
	</ul>
</div>
