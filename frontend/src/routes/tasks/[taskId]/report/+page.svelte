<script lang="ts">
	import Table from '$lib/components/report/Table.svelte';
	import UserIcon from '$lib/components/users/UserIcon.svelte';

	let { data } = $props();
</script>

<svelte:head>
	<title>Rapport - Alla uppgifter</title>
</svelte:head>

<div class="p-4">
	<Table
		rows={data.rows}
		rowName={(row) => `${row.item.name} (${row.item.liuId})`}
		csvTitle="Person (LIUId)"
		csvFilename="Rapport-{data.task.name}({data.task.activity})-{data.year} (Skapad )"
	>
		{#snippet formatRowName(user)}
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
		{/snippet}
	</Table>
</div>
