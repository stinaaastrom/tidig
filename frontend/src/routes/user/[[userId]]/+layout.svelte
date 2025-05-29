<script lang="ts">
	import { page } from '$app/state';
	import Tabs from '$lib/components/layout/Tabs.svelte';
	import type { Route } from '$lib/components/layout/types';
	import { ArrowLeft } from 'phosphor-svelte';

	let { data, children } = $props();

	// If we are on the user profile page, we dont need the userId in the path.
	const getPath = () => {
		if (page.params.userId) return `/user/${page.params.userId}`;
		return '/user';
	};

	const routes: Route[] = $derived.by(() => {
		const items = [
			{
				href: `${getPath()}`,
				label: 'Profil'
			},
			{
				href: `${getPath()}/tasks`,
				label: 'Uppgifter'
			}
		];

		if (data.session.role === 'Admin') {
			items.push({
				href: `${getPath()}/report`,
				label: 'Rapport'
			});
		}

		return items;
	});
</script>

<button
	onclick={() => history.back()}
	class="flex cursor-pointer items-center gap-1 hover:underline"
>
	<ArrowLeft size="12" />
	Tillbaka
</button>

<h1 class="text-2xl font-bold">Profil - <span class="font-normal">{data.user.name}</span></h1>

<Tabs {routes} replaceState={true}>
	{@render children()}
</Tabs>
