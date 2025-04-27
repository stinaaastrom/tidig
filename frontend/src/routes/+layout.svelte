<script lang="ts">
	import '../app.css';
	import Navbar from '$lib/components/Navbar.svelte';
	import { createApiClient } from '$lib/api';
	let { children, data } = $props();

	const api = createApiClient('https://food-be.jakobtor.casa', {
		axiosConfig: {
			params: {
				SessionId: data.sessionId
			},
			headers: {
				Authorization: `Bearer ${data.sessionId}`
			},
			withCredentials: true
		}
	});
</script>

<div class="flex h-screen min-h-screen flex-col overflow-y-scroll">
	<Navbar {...data} />
	<div class="mx-auto flex w-full flex-grow flex-col gap-4 px-3 py-6 sm:max-w-[80%]">
		{@render children()}
	</div>
	<button
		onclick={async () => {
			const res = await api.Task_GetTaskList();
			console.warn(res);
		}}
		class="btn">Test</button
	>
	<footer class="flex justify-center p-2 text-sm">LiU Tidsredovisningssystem</footer>
</div>
