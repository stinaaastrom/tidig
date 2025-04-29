<script lang="ts">
	import { page } from '$app/state';
	import { goto } from '$app/navigation';
	import { setParam } from '$lib/state.svelte';

	type Props = {
		data: {
			filteredBy: string;
		};
	};

	let { data }: Props = $props();

	let status = $state(false);

	$effect(() => {
		const url = page.url;
		status = url.searchParams.get('filter') === 'Active';
	});

	function toggleStatus() {
		const url = new URL(page.url);
		status = !status;
		data.filteredBy = status ? 'Active' : 'All';
		url.searchParams.set('filter', `${data.filteredBy}`);
		goto(setParam('filter', data.filteredBy), { replaceState: true, keepFocus: true });
	}
</script>

<button class="flex cursor-pointer items-center gap-4 p-2" onclick={() => toggleStatus()}>
	<input
		type="checkbox"
		checked={status}
		class="checkbox"
		onclick={(event) => event.stopPropagation()}
		onchange={toggleStatus}
	/>
	<p class="hidden sm:block">Visa enbart aktiva uppgifter</p>
	<p class="block sm:hidden">Aktiva uppgifter</p>
</button>
