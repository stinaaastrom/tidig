<script lang="ts">
	import { goto } from '$app/navigation';
	import { TIMEZONE } from '$lib';
	import Tabs from '$lib/components/layout/Tabs.svelte';
	import { getBooleanParam, setParam } from '$lib/params/client';
	import { today } from '@internationalized/date';
	import { ArrowCounterClockwise, ArrowLeft, ArrowRight } from 'phosphor-svelte';
	import { cubicInOut } from 'svelte/easing';
	import { fly } from 'svelte/transition';
	import type { Route } from '$lib/types';
	import YearSelector from '$lib/components/report/YearSelector.svelte';

	const SHORT_YEAR = -2;

	let { data, children } = $props();

	let excludeEmpty = $derived(getBooleanParam('excludeEmpty', true));
	let todayDate = $derived(today(TIMEZONE));

	const routes = $derived.by(() => {
		const items: Route[] = [
			{
				href: '/reports',
				label: 'Alla uppgifter'
			}
		];

		if (data.session.role !== 'User') {
			items.push(
				{ href: '/reports/users', label: 'Alla användare' },
				{ href: '/reports/user', label: 'Användare' },
				{ href: '/reports/task', label: 'Uppgift' }
			);
		}

		return items;
	});
</script>

<!-- <h1 class="text-2xl font-bold">Rapporter</h1> -->

<div class="flex items-center justify-between">
	<h1 class="text-2xl font-bold">Rapporter</h1>
	<div class="flex flex-col items-end gap-4 sm:flex-row sm:items-center">
		<label class="label order-2 text-sm sm:order-1">
			<input
				bind:checked={excludeEmpty}
				onchange={() => {
					goto(setParam('excludeEmpty', excludeEmpty));
				}}
				type="checkbox"
				class="toggle toggle-primary"
			/>
			Exkludera tomma
		</label>
		<div class="order-1 flex flex-row items-end gap-2 sm:order-2">
			<YearSelector year={data.year} />
		</div>
	</div>
</div>

<Tabs {routes} replaceState={false}>
	{@render children()}
</Tabs>
