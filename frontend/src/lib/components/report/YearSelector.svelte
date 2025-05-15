<script lang="ts">
	import { TIMEZONE } from '$lib';
	import { setParam } from '$lib/params/client';
	import { today } from '@internationalized/date';
	import { ArrowCounterClockwise, ArrowLeft, ArrowRight } from 'phosphor-svelte';
	import { cubicInOut } from 'svelte/easing';
	import { fly } from 'svelte/transition';

	const SHORT_YEAR = -2;

	type Props = {
		year: number;
	};

	let { year }: Props = $props();

	let todayDate = $derived(today(TIMEZONE));
</script>

<div class="join font-mono">
	<a
		href={setParam('year', year - 1)}
		data-sveltekit-replacestate
		class="btn join-item btn-sm sm:btn-md px-1 font-normal sm:px-3"
		><ArrowLeft />

		{String(year - 1).slice(SHORT_YEAR)}
	</a>
	<a
		href={setParam('year', null)}
		data-sveltekit-replacestate
		class="join-item btn btn-sm sm:btn-md relative w-20 px-1 font-bold sm:px-3"
	>
		{year}
		{#if todayDate.year !== year}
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
		href={setParam('year', year + 1)}
		data-sveltekit-replacestate
		class="btn join-item btn-sm sm:btn-md px-1 font-normal sm:px-3"
	>
		{String(year + 1).slice(SHORT_YEAR)}
		<ArrowRight /></a
	>
</div>
