<script lang="ts">
	import ReportTable from '$lib/components/report/ReportTable.svelte';
	import UserIcon from '$lib/components/users/UserIcon.svelte';
	import { setParam } from '$lib/params.js';
	import { ArrowUpRight } from 'phosphor-svelte';

	let { data } = $props();
</script>

<svelte:head>
	<title>Rapport - användare</title>
</svelte:head>

<div class="p-4">
	<h2 class="text-xl">Arbetad tid för alla användare</h2>
	<ReportTable
		rows={data.rows}
		rowName={(row) => `${row.item.name} (${row.item.liuId})`}
		csvTitle="Person (LIUId)"
		csvFilename="Rapport-Användare-{data.year} (Skapad {data.today})"
	>
		{#snippet formatRowName(user)}
			<div class="flex h-full w-full items-center justify-between">
				<a
					href="/user/{user.id}"
					class="flex items-center gap-4 pl-2"
					title="{user.name} ({user.liuId})"
				>
					<UserIcon {user} class="font-normal" />
					<div class="link">
						<h2 class="font-bold">{user.name}</h2>
						<h3 class="font-normal">{user.email}</h3>
					</div>
				</a>

				<a href={setParam('user', user.id, '/reports/user')} class="btn btn-sm btn-square">
					<ArrowUpRight size="16" />
				</a>
			</div>
		{/snippet}
	</ReportTable>
</div>
