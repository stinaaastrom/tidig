<script lang="ts">
	import { page } from '$app/state';

	type Props = {
		currentPage: number;
		searchQuery: string;
	};

	let { currentPage, searchQuery }: Props = $props();
	let sortParam = $state('');

	function sortLink(sort: string) {
		sort = `${sort}Asc` === sortParam ? `${sort}Desc` : `${sort}Asc`;
		const href = `/tasks?sort=${sort}&currentPage=${currentPage}&searchQuery=${searchQuery}`;
		return `${href}`;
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
			<a href={sortLink('favorite')}> Favorit </a>
		</li>
		<li>
			<a href={sortLink('name')}> Namn </a>
		</li>
		<li>
			<a href={sortLink('activity')}> Aktivitet </a>
		</li>
		<li>
			<a href={sortLink('status')}> Status </a>
		</li>
		<li>
			<a href={sortLink('startDate')}> Startdatum </a>
		</li>
		<li>
			<a href={sortLink('members')}> Medlemmar </a>
		</li>
	</ul>
</div>
