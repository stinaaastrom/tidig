<script lang="ts">
	type Props = {
		limit: number;
		skip: number;
	};

	let { limit, skip }: Props = $props();
</script>

<div class="join mt-4">
	<details class="dropdown sm:hidden">
		<summary class="btn m-1">Sortera efter</summary>
		<ul class="menu dropdown-content bg-base-100 rounded-box z-1 w-52 p-2 shadow-sm">
			<li>
				<a href="/tasks?sort=name&limit={limit}&skip={skip}"> Namn </a>
			</li>
			<li>
				<a href="/tasks?sort=activity&limit={limit}&skip={skip}"> Aktivitet </a>
			</li>
			<li>
				<a href="/tasks?sort=status&limit={limit}&skip={skip}"> Status </a>
			</li>
			<li>
				<a href="/tasks?sort=created&limit={limit}&skip={skip}"> Startdatum </a>
			</li>
			<li>
				<a href="/tasks?sort=members&limit={limit}&skip={skip}"> Medlemmar </a>
			</li>
		</ul>
	</details>
</div>
