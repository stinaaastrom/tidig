<script lang="ts">
	import UserIcon from '$lib/components/users/UserIcon.svelte';
	import { page } from '$app/state';
	import { superForm } from 'sveltekit-superforms';
	import { toast } from 'svelte-sonner';

	const DEFAULT_RATE = 100;
	const NEXT_RATE = 5;
	const PERCENTAGES = Array.from({ length: 20 }, (_, i) => DEFAULT_RATE - i * NEXT_RATE);

	let { data } = $props();

	const { form, enhance, submit } = superForm(data.form, {
		dataType: 'json',
		resetForm: false,
		onChange: () => submit(),
		onResult: async ({ result }) => {
			if (result.type === 'error' || result.type === 'failure') {
				toast.error('Något gick fel när sysselsättningsgraden skulle uppdateras');
			} else {
				toast.success('Sysselsättningsgrad har uppdaterats');
			}
		}
	});
</script>

<svelte:head>
	<title>Profil - {$form.name}</title>
</svelte:head>

<div class="flex w-full flex-col items-center gap-4 p-4 sm:flex-row sm:p-0">
	<div class="flex h-full items-center justify-center">
		<UserIcon user={$form} class="size-24 text-4xl" />
	</div>
	<div class="flex w-full flex-col gap-4 text-2xl font-bold">
		<div class="flex flex-col gap-4 text-xl">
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
					<form method="POST" use:enhance>
						<select class="select select-primary w-24" bind:value={$form.employmentPercentage}>
							{#each PERCENTAGES as percent (percent)}
								<option selected={percent === $form.employmentPercentage} value={percent}
									>{percent}%</option
								>
							{/each}
						</select>
					</form>
				</div>
			{/if}
		</div>
	</div>
</div>
