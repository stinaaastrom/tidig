<script lang="ts">
	import { Triangle } from 'phosphor-svelte';

	interface Props {
		sortParam: string;
		name: string;
	}

	let { sortParam, name }: Props = $props();
</script>

<button
	class={{
		hidden: !sortParam.startsWith(name),
		'rotate-180': sortParam.endsWith('Asc')
	}}
>
	<Triangle size="12" weight="fill" />
</button>
