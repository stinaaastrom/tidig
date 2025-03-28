<script lang="ts">
	import { Combobox, type WithoutChildrenOrChild, mergeProps } from 'bits-ui';

	type Item = { value: string; label: string };

	type Props = Combobox.RootProps & {
		items: Item[];
		inputProps?: WithoutChildrenOrChild<Combobox.InputProps>;
		contentProps?: WithoutChildrenOrChild<Combobox.ContentProps>;
	};

	let {
		items,
		value = $bindable(),
		open = $bindable(false),
		inputProps,
		contentProps,
		...restProps
	}: Props = $props();

	let searchValue = $state('');

	const filteredItems = $derived.by(() => {
		if (searchValue === '') return items;
		return items.filter((item) => item.label.toLowerCase().includes(searchValue.toLowerCase()));
	});

	function handleInput(e: Event & { currentTarget: HTMLInputElement }) {
		searchValue = e.currentTarget.value;
	}

	function handleOpenChange(newOpen: boolean) {
		if (!newOpen) searchValue = '';
	}

	const mergedRootProps = $derived(mergeProps(restProps, { onOpenChange: handleOpenChange }));
	const mergedInputProps = $derived(mergeProps(inputProps, { oninput: handleInput }));
</script>

<Combobox.Root bind:value bind:open {...mergedRootProps}>
	<div class="relative">
		<Combobox.Input
			class="input"
			placeholder="Search a fruit"
			aria-label="Search a fruit"
			{...mergedInputProps}
		/>
		<Combobox.Trigger class="absolute top-1 right-2">Open</Combobox.Trigger>
	</div>
	<Combobox.Portal>
		<Combobox.Content
			class="card bg-base-100 w-[var(--bits-combobox-anchor-width)] min-w-[var(--bits-combobox-anchor-width)] p-2 select-none"
			{...contentProps}
		>
			{#each filteredItems as item, i (i + item.value)}
				<Combobox.Item
					value={item.value}
					label={item.label}
					class="data-highlighted:bg-base-200 rounded-md p-2"
				>
					{#snippet children({ selected })}
						{item.label}
						{selected ? '✅' : ''}
					{/snippet}
				</Combobox.Item>
			{:else}
				<span> No results found </span>
			{/each}
		</Combobox.Content>
	</Combobox.Portal>
</Combobox.Root>
