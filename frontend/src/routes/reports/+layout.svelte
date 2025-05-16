<script lang="ts">
	import Tabs from '$lib/components/layout/Tabs.svelte';
	import type { Route } from '$lib/types';
	import GuideDialog from '$lib/components/GuideDialog.svelte';
	import { reportManual } from '$lib/manuals/reportManual.js';
	import YearSelector from '$lib/components/report/YearSelector.svelte';
	import ExcludeEmpty from '$lib/components/report/ExcludeEmpty.svelte';

	let { data, children } = $props();

	const routes: Route[] = $derived.by(() => {
		const items = [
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

<div class="flex items-center justify-between">
	<div class="tooltip flex items-center gap-4">
		<h1 class="text-2xl font-bold">Rapporter</h1>
		<div
			class="tooltip tooltip-bottom z-50 hidden items-center gap-4 sm:flex"
			data-tip="Öppna manual."
		>
			<GuideDialog pages={reportManual} />
		</div>
	</div>
	<div class="flex flex-col items-end gap-4 sm:flex-row sm:items-center">
		<div class="order-2 sm:order-1">
			<ExcludeEmpty />
		</div>
		<div class="order-1 flex flex-row items-end gap-2 sm:order-2">
			<YearSelector year={data.year} />
		</div>
	</div>
</div>

<Tabs {routes} replaceState={false}>
	{@render children()}
</Tabs>
