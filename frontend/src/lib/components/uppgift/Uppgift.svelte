<script lang="ts">
	import MemberGroup from './MemberGroup.svelte';

	interface Props {
		name: string;
		count: number;
		activity: string;
		status: string;
		date: string;
	}

	let { name, count, activity, status, date }: Props = $props();

	let users = Array(11).fill(
		'https://img.daisyui.com/images/stock/photo-1534528741775-53994a69daeb.webp'
	);
</script>

<div class="bg-base-300 rounded-box flex max-w-lg flex-col gap-2 p-4">
	<div class="mb-4 flex items-center justify-between">
		<h2 class="text-lg font-bold">{name}</h2>
		<button class="btn btn-primary">Redigera</button>
	</div>
	<div class="flex items-center justify-between">
		<p class="text-md">Aktivitet</p>
		{activity}
	</div>
	<div class="flex items-center justify-between">
		<p class="text-md">Medlemmar: {count}</p>
		<!-- showprofile photos -->
		<MemberGroup avatars={users} />
	</div>
	<div>
		<div class="flex items-center justify-between">
			<p class="text-md">Start</p>
			<p class="text-md">Status</p>
		</div>
		<div class="flex items-center justify-between">
			<p class="font-bold">{date}</p>
			<p class="font-bold">{status}</p>
		</div>
	</div>
</div>
