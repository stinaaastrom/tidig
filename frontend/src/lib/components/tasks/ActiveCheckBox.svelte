<script lang="ts">
	import { page } from '$app/state';
	import { goto } from '$app/navigation';

	let status = $state(false);

	function toggleStatus() {
		const url = new URL(page.url);
		status = !status;
		const statusQuery = status ? 'active' : 'all';
		url.searchParams.set('filter', `${statusQuery}`);
		goto(`${url.pathname}?${url.searchParams.toString()}`, { replaceState: true });
	}
</script>

<div class="flex items-center gap-4 p-2">
	<p class="hidden sm:block">Visa enbart aktiva uppgifter</p>
	<input type="checkbox" checked={status} class="checkbox" onchange={toggleStatus} />
	<p class="block sm:hidden">Aktiva uppgifter</p>
</div>
