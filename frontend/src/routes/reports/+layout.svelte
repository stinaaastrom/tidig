<script lang="ts">
	import Tabs from '$lib/components/layout/Tabs.svelte';
	import { setParam } from '$lib/state.svelte';
	import { ArrowLeft, ArrowRight } from 'phosphor-svelte';

	let { data, children } = $props();
</script>

<!-- <h1 class="text-2xl font-bold">Rapporter</h1> -->

<div class="flex justify-between p-4">
	<h1 class="text-2xl font-bold">Rapporter <span class="font-light">- {data.year}</span></h1>
	<div class="join">
		<div class="tooltip" data-tip="Föregående år">
			<a href={setParam('year', data.year - 1)} class="btn join-item btn-sm sm:btn-md"
				><ArrowLeft /></a
			>
		</div>
		<div class="tooltip" data-tip="Nuvarande år">
			<a href={setParam('year', null)} class="btn join-item btn-sm sm:btn-md"> Idag </a>
		</div>
		<div class="tooltip" data-tip="Nästa år">
			<a href={setParam('year', data.year + 1)} class="btn join-item btn-sm sm:btn-md"
				><ArrowRight /></a
			>
		</div>
	</div>
</div>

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
