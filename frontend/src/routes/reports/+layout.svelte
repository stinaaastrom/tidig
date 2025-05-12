<script lang="ts">
	import { goto } from '$app/navigation';
	import { TIMEZONE } from '$lib';
	import Tabs from '$lib/components/layout/Tabs.svelte';
	import { getBooleanParam, setParam } from '$lib/params/client';
	import { today } from '@internationalized/date';
	import { ArrowLeft, ArrowRight } from 'phosphor-svelte';

	let { data, children } = $props();

	let excludeEmpty = $derived(getBooleanParam('excludeEmpty', true));

	const routes = $derived.by(() => {
		const items = [
			{
				href: `/reports`,
				label: 'Alla uppgifter'
			}
		];

		if (data.session.role !== 'User') {
			items.push(
				{ href: `/reports/users`, label: 'Alla användare' },
				{ href: `/reports/user`, label: 'Användare' },
				{ href: `/reports/task`, label: 'Uppgift' }
			);
		}

		return items;
	});
</script>

<!-- <h1 class="text-2xl font-bold">Rapporter</h1> -->

<div class="flex justify-between">
	<h1 class="text-2xl font-bold">Rapporter <span class="font-light">- {data.year}</span></h1>
	<div class="flex items-center gap-4">
		<label class="label text-sm">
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

		<div class="join">
			<div class="tooltip" data-tip="Föregående år">
				<a href={setParam('year', data.year - 1)} class="btn join-item btn-sm sm:btn-md"
					><ArrowLeft /></a
				>
			</div>
			<!-- <div class="tooltip" data-tip="Nuvarande år"> -->
			<a href={setParam('year', null)} class="btn join-item btn-sm sm:btn-md">
				{today(TIMEZONE).year}
			</a>
			<!-- </div> -->
			<div class="tooltip" data-tip="Nästa år">
				<a href={setParam('year', data.year + 1)} class="btn join-item btn-sm sm:btn-md"
					><ArrowRight /></a
				>
			</div>
		</div>
	</div>
</div>

<Tabs {routes} replaceState={false}>
	{@render children()}
</Tabs>
