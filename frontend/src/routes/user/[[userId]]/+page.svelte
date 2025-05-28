<script lang="ts">
	import { page } from '$app/state';
	import { MINUTES } from '$lib';
	import UserIcon from '$lib/components/users/UserIcon.svelte';
	import { toast } from 'svelte-sonner';
	import { superForm } from 'sveltekit-superforms';

	const PADDING = 2;

	const DEFAULT_RATE = 100;
	const NEXT_RATE = 5;
	const PERCENTAGES = Array.from({ length: 20 }, (_, i) => DEFAULT_RATE - i * NEXT_RATE);

	let { data } = $props();

	// Form management using sveltekit-superforms
	// https://superforms.rocks/get-started
	const { form, enhance, isTainted, tainted } = superForm(data.form, {
		dataType: 'json',
		resetForm: false,
		onResult: async ({ result }) => {
			if (result.type === 'error' || result.type === 'failure') {
				toast.error('Något gick fel när sysselsättningsgraden skulle uppdateras');
			} else {
				toast.success('Sysselsättningsgrad har uppdaterats');
			}
		}
	});

	// This is a hacky workaround to get the correct date format for the input field
	const getTimeZoneOffset = () => {
		const offset = new Date().getTimezoneOffset();
		const sign = offset <= 0 ? '+' : '-';
		const pad = (n: number) => String(Math.floor(Math.abs(n))).padStart(PADDING, '0');
		const hours = pad(offset / -MINUTES);
		const minutes = pad(offset % MINUTES);
		return `${sign}${hours}:${minutes}`;
	};
</script>

<svelte:head>
	<title>Profil - {$form.name}</title>
</svelte:head>

<div class="flex w-full flex-col items-center gap-4 p-4 sm:flex-row sm:p-0">
	<div class="flex h-full items-center justify-center">
		<UserIcon user={$form} class="size-24 text-4xl" />
	</div>
	<form method="POST" use:enhance class="flex w-full flex-col gap-4 text-xl font-bold">
		<div>Detaljer:</div>
		<div>Namn: <span class="font-light">{$form.name}</span></div>
		<div>LiuId: <span class="font-light">{$form.liuId}</span></div>
		<div>
			Email: <span class="font-light">
				<a href="mailto:{$form.email}" class="link">
					{$form.email}
				</a>
			</span>
		</div>
		{#if page.url.pathname === '/user'}
			<div class="flex items-center gap-2">
				Sysselsättningsgrad:
				<select class="select select-primary w-24" bind:value={$form.employmentPercentage}>
					{#each PERCENTAGES as percent (percent)}
						<option selected={percent === $form.employmentPercentage} value={percent}
							>{percent}%</option
						>
					{/each}
				</select>
			</div>
			<div class="flex items-center gap-2">
				<h1>Startdatum:</h1>
				<fieldset class="fieldset">
					<!-- https://svelte.dev/docs/svelte/bind#Function-bindings -->
					<input
						bind:value={
							() => $form.startDate?.split('T')[0],
							(v) => ($form.startDate = `${v}T00:00:00${getTimeZoneOffset()}`)
						}
						type="date"
						class="input border-primary select-primary w-full pr-4"
					/>
				</fieldset>
			</div>
			<button
				type="submit"
				disabled={!isTainted($tainted)}
				class="btn btn-md sm:btn-wide btn-primary w-full">Spara</button
			>
		{/if}
	</form>
</div>
