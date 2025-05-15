<script lang="ts">
	import { ArrowRight, List, Minus, X } from 'phosphor-svelte';
	import { page } from '$app/state';
	import { goto, onNavigate } from '$app/navigation';
	import type { ThemeController } from '$lib/state.svelte';
	import UserIcon from './users/UserIcon.svelte';
	import type { SessionData } from '$lib/api';
	import { slide } from 'svelte/transition';
	import { cubicInOut } from 'svelte/easing';

	type Props = {
		theme: ThemeController;
		session: SessionData;
	};

	let { theme, session }: Props = $props();

	let open = $state(false);

	onNavigate(() => {
		open = false;
	});

	const buttons = [
		{ name: 'Tidsredovisning', link: '/' },
		{ name: 'Uppgifter', link: '/tasks' },
		{ name: 'Rapporter', link: '/reports' },
		{ name: 'Statistik', link: '/statistics' }
	];

	// To avoid flickering on page load, a theme cookie is set
	// the backend will read this cookie and set the theme accordingly
	// before the page is rendered
	$effect(() => {
		const oneYearFromNow = new Date();
		oneYearFromNow.setFullYear(oneYearFromNow.getFullYear() + 1);
		document.cookie = `theme=${theme.selectedTheme}; expires=${oneYearFromNow.toUTCString()}; path=/`;
	});
</script>

<div class="bg-neutral text-neutral-content sticky top-0 z-50 flex justify-center">
	<div class="flex w-full items-center justify-between px-3 xl:max-w-[80%]">
		<div class="flex gap-4 sm:hidden">
			<label class="swap">
				<!-- this hidden checkbox controls the state -->
				<input bind:checked={open} type="checkbox" />
				<X size="32" class="swap-on" />
				<List size="32" class="swap-off" />
			</label>
		</div>

		<div class="hidden h-full sm:flex">
			{#each buttons as item, index (item.name)}
				{@const isActive =
					page.url.pathname.startsWith(item.link) &&
					(item.link !== '/' || page.url.pathname === '/')}
				<!-- class="btn btn-neutral focus-visible:outline-primary h-full rounded-none border-y-4 px-4 text-xl shadow-none"
				class:border-b-primary={isActive} -->
				<a
					class={[
						'btn btn-neutral h-full rounded-none border-y-4 px-4 text-xl shadow-none',
						isActive && 'border-b-primary',
						index === 0 && 'pl-0'
					]}
					href={item.link}
				>
					{item.name}
				</a>
			{/each}
		</div>
		<div
			onclick={() => (open = false)}
			class="dropdown dropdown-end sm:dropdown-center dropdown-hover"
			role="button"
			tabindex="0"
			aria-haspopup="true"
			aria-expanded={open}
			onkeydown={(e) => e.key === 'Enter' && (open = false)}
		>
			<div
				class="btn btn-neutral flex h-full cursor-pointer items-center gap-2 rounded-none py-2 pr-0 shadow-none"
				role="button"
				tabindex="0"
			>
				<UserIcon user={session.user} />
				<span class="hidden flex-col sm:flex"> {session.user.name} </span>
				{#if session.role === 'Admin'}
					<div class="badge badge-sm badge-accent -order-1 sm:order-3">Admin</div>
				{/if}
			</div>
			<div
				class="card card-border bg-base-100 dropdown-content rounded-box text-base-content top-11 z-1 flex w-64 flex-col justify-start gap-4 p-4 font-light shadow-sm"
				tabindex="-1"
			>
				<div class="flex items-center gap-4">
					<UserIcon user={session.user} />
					<div>
						<h2 class="font-bold">{session.user.name}</h2>
						<h3>{session.user.email}</h3>
					</div>
				</div>

				<div class="join">
					<input
						class="join-item checked:bg-primary btn theme-controller w-full shrink checked:!outline-none"
						type="radio"
						name="options"
						aria-label="Mörkt"
						value="dark"
						bind:group={theme.selectedTheme}
					/>
					<input
						class="join-item btn checked:bg-primary theme-controller w-full shrink checked:!outline-none"
						type="radio"
						name="options"
						aria-label="Ljust"
						value="light"
						bind:group={theme.selectedTheme}
					/>
					<input
						class="join-item btn checked:bg-primary theme-controller w-full shrink checked:!outline-none"
						type="radio"
						name="options"
						aria-label="Auto"
						value="default"
						bind:group={theme.selectedTheme}
					/>
				</div>
				<a href="/user" class="btn btn-ghost justify-start font-light">Profil</a>

				<!-- <a href="/settings" class="btn btn-ghost justify-start font-light"> Inställningar </a> -->
				<button class="btn btn-ghost justify-start font-light" onclick={() => goto('/logout')}>
					Logga ut
				</button>
			</div>
		</div>

		{#if open}
			<div
				transition:slide={{ axis: 'y', easing: cubicInOut, duration: 150 }}
				class="bg-neutral absolute top-11 left-0 z-50 flex w-full flex-col sm:hidden"
			>
				{#each buttons as item (item.name)}
					{@const isActive =
						page.url.pathname.startsWith(item.link) &&
						(item.link !== '/' || page.url.pathname === '/')}
					<a
						href={item.link}
						class="btn btn-neutral justify-between rounded-none border-x-4 px-4 py-8 text-left text-xl shadow-none"
						class:border-l-primary={isActive}
					>
						{item.name}
						{#if isActive}
							<Minus />
						{:else}
							<ArrowRight />
						{/if}
					</a>
				{/each}
			</div>
		{/if}
	</div>
</div>
