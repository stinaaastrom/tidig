<script lang="ts">
	import NumberFlow from '@number-flow/svelte';

	type Props = {
		date: Date;
		class?: string;
	};
	let { date, class: className }: Props = $props();
</script>

<div
	style="font-variant-numeric: tabular-nums; --number-flow-char-height: 0.85em"
	class="flex items-baseline font-semibold {className}"
>
	<NumberFlow trend={1} value={date.getHours()} format={{ minimumIntegerDigits: 2 }} />
	<NumberFlow
		prefix=":"
		trend={1}
		value={date.getMinutes()}
		digits={{ 1: { max: 5 } }}
		format={{ minimumIntegerDigits: 2 }}
	/>
	<NumberFlow
		prefix=":"
		trend={1}
		value={date.getSeconds()}
		digits={{ 1: { max: 5 } }}
		format={{ minimumIntegerDigits: 2 }}
	/>
</div>
