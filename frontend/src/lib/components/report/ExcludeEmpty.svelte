<script lang="ts">
	import { goto } from '$app/navigation';
	import { setParam } from '$lib/params/client';
	import { getBooleanParam } from '$lib/params/client';

	let excludeEmpty = $derived(getBooleanParam('excludeEmpty', true));
</script>

<label class="label text-sm">
	<input
		bind:checked={excludeEmpty}
		onchange={() => {
			goto(setParam('excludeEmpty', excludeEmpty), { replaceState: true });
		}}
		type="checkbox"
		class="toggle toggle-primary"
	/>
	Exkludera tomma rader
</label>
