<script lang="ts">
	import UserIcon from 'C:/Users/anton/pum2-tidsredovisningssystem/frontend/src/lib/components/tasks/UserIcon.svelte';

	export let liuId;
</script>

<div class="flex w-full flex-col items-center gap-4 p-10 sm:flex-row sm:items-start sm:gap-10">
	<div>
		<UserIcon {liuId} iconSize="size-30" textSize="text-7xl" />
	</div>
	<div class="flex w-full flex-col gap-5 text-2xl font-bold">
		<h1>Profil</h1>
		<div class=" flex gap-10">
			<div class="flex flex-col gap-2 text-xl font-bold">
				<h1>Namn:</h1>
				<h1>LiuId:</h1>
			</div>
			<div class="flex flex-col gap-2 text-xl font-light">
				<h1>Namn?</h1>
				<h1>{liuId}</h1>
			</div>
		</div>
	</div>
</div>
