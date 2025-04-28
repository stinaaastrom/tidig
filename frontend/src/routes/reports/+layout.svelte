<script lang="ts">
	import Tabs from '$lib/components/layout/Tabs.svelte';

	let { children } = $props();
</script>

<Tabs
	routes={[
		{
			href: `/reports`,
			label: 'Alla Uppgifter'
		},
		{
			href: `/reports/users`,
			label: 'Alla Användare'
		},
		{
			href: `/reports/user`,
			label: 'Användare'
		},
		{
			href: `/reports/task`,
			label: 'Uppgift'
		},
		{
			href: `/reports/old`,
			label: 'Dynamiskt'
		}
	]}
	{children}
/>
