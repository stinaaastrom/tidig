const quotes = [
	'A leader leads by example not by force.',
	'All warfare is based on deception.',
	'If fighting is sure to result in victory, then you must fight.',
	'To a surrounded enemy, you must leave a way of escape.',
	'To know your Enemy, you must become your Enemy.',
	'Opportunities multiply as they are seized.',
	'Pretend inferiority and encourage his arrogance.',
	'Build your opponent a golden bridge to retreat across.',
	'Swift as the wind. Quiet as the forest. Conquer like the fire. Steady as the mountain.',
	'There is no instance of a nation benefitting from prolonged warfare.',
	'He who knows when he can fight and when he cannot will be victorious.'
];

// export as default
const getRandomQuote = () => {
	const randomIndex = Math.floor(Math.random() * quotes.length);
	return quotes[randomIndex];
};

export { getRandomQuote };
