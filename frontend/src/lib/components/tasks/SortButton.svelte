<script lang="ts">
    import { Triangle } from 'phosphor-svelte';
    
    interface Props {
		sortParam: string;
        name: string;
	}

	let { sortParam, name }: Props = $props();
</script>

<button class="{sortParam === name + 'Asc' ? 'rotate-180'
: sortParam === name + 'Desc'
    ? 'rotate-0'
    : 'hidden'} bg-primary border-2 rounded-md px-0.5">
    <Triangle size="16" weight="fill" />
</button>
