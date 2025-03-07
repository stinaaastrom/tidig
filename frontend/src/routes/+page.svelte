<script lang="ts">
	import { enhance } from '$app/forms';
	import type { PageProps } from './$types';
	let { data }: PageProps = $props();
</script>

<div class="h-screen">
	<div class="flex h-full flex-row">
		<div class="flex h-full w-full items-center justify-center bg-amber-300">
			<form
				use:enhance
				class="flex flex-col gap-1"
				method="POST"
				action="?/report"
				onsubmit={(event) => {
					event.preventDefault();
				}}
			>
				<div>
					<label for="time">TIME: </label>
					<input class="bg-white" type="time" name="time" required />
				</div>
				<button class="bg-white hover:cursor-pointer hover:bg-gray-200" type="submit">SUBMIT</button
				>
			</form>
		</div>
		<div class="flex h-full w-full flex-col items-center justify-center gap-0.5 bg-amber-600"></div>
	</div>
</div>
