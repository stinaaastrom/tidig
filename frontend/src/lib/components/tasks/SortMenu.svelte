<script lang="ts">
	type Props = {
		currentPage: number;
		searchQuery: string;
	};

	let { currentPage, searchQuery }: Props = $props();
</script>

<!-- Sortera efter -->
<div class="join mt-4">
	<details class="dropdown sm:hidden">
		<summary class="btn m-1">Sortera efter</summary>
		<ul class="menu dropdown-content bg-base-100 rounded-box z-1 w-52 p-2 shadow-sm">
			<li>
				<a href="/tasks?sort=name&currentPage={currentPage}&searchQuery={searchQuery}"> Namn </a>
			</li>
			<li>
				<a href="/tasks?sort=activity&currentPage={currentPage}&searchQuery={searchQuery}">
					Aktivitet
				</a>
			</li>
			<li>
				<a href="/tasks?sort=status&currentPage={currentPage}&searchQuery={searchQuery}">
					Status
				</a>
			</li>
			<li>
				<a href="/tasks?sort=created&currentPage={currentPage}&searchQuery={searchQuery}">
					Startdatum
				</a>
			</li>
			<li>
				<a href="/tasks?sort=members&currentPage={currentPage}&searchQuery={searchQuery}">
					Medlemmar
				</a>
			</li>
		</ul>
	</details>
</div>
