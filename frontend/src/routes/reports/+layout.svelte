<script lang="ts">
	import { goto } from '$app/navigation';
	import { TIMEZONE } from '$lib';
	import Tabs from '$lib/components/layout/Tabs.svelte';
	import { getBooleanParam, setParam } from '$lib/params/client';
	import { today } from '@internationalized/date';
	import { ArrowCounterClockwise, ArrowLeft, ArrowRight, Book } from 'phosphor-svelte';
	import { cubicInOut } from 'svelte/easing';
	import { fly } from 'svelte/transition';
	import type { Route } from '$lib/types';
	import GuideDialog from '$lib/components/GuideDialog.svelte';
	import { reportManual } from '$lib/manuals/reportManual.js';

	let guide: { open(): void };

	let { data, children } = $props();

	let excludeEmpty = $derived(getBooleanParam('excludeEmpty', true));
	let todayDate = $derived(today(TIMEZONE));

	const routes = $derived.by(() => {
		const items: Route[] = [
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

<div class="flex items-center justify-between">
	<div class="tooltip flex items-center gap-4">
		<h1 class="text-2xl font-bold">Rapporter</h1>
		<div
			class="tooltip tooltip-bottom z-50 flex hidden items-center gap-4 sm:flex"
			data-tip="Öppna manual."
		>
			<Book class="btn btn-sm btn-primary" onclick={() => guide.open()}></Book>
		</div>
	</div>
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
			<div class="join font-mono">
				<a
					href={setParam('year', data.year - 1)}
					class="btn join-item btn-sm sm:btn-md px-1 font-normal sm:px-3"
					><ArrowLeft />

					{String(data.year - 1).slice(-2)}
				</a>
				<a
					href={setParam('year', null)}
					class="join-item btn btn-sm sm:btn-md relative w-20 px-1 font-bold sm:px-3"
				>
					{data.year}

					{#if todayDate.year !== data.year}
						<div
							transition:fly={{ duration: 200, easing: cubicInOut, y: -5 }}
							class="btn btn-xs btn-primary absolute bottom-7 sm:bottom-8"
						>
							<ArrowCounterClockwise size="16" />
							<span class="font-mono"> I år </span>
						</div>
					{/if}
				</a>
				<a
					href={setParam('year', data.year + 1)}
					class="btn join-item btn-sm sm:btn-md px-1 font-normal sm:px-3"
				>
					{String(data.year + 1).slice(-2)}
					<ArrowRight /></a
				>
			</div>
		</div>
	</div>
</div>

<Tabs {routes} replaceState={false}>
	{@render children()}
</Tabs>

<!-- GuideDialog dialog -->
<GuideDialog bind:this={guide} pages={reportManual} />
